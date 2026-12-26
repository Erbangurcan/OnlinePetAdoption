# K-08 - Deployment and Rollback

## 1. Deployment Environment

- Application: Online Pet Adoption Site
- Framework: ASP.NET Core .NET 10
- Packaging: Docker
- CI/CD: GitHub Actions
- Test environment: Temporary Linux runner
- Application port: 8080
- Health endpoint: /health
- Persistent storage: JSON file in a Docker volume

## 2. Versioned Build

GitHub Actions builds and tests the application before creating a Docker image.

Each image is tagged with the exact Git commit SHA. The packaged image is
uploaded as a downloadable artifact named `online-pet-adoption-<SHA>`.

Since K-27 the artifact also holds `online-pet-adoption.tar.gz.sha256` and
`image-id.txt`, and the job summary lists the image, image ID, SHA-256 and data
format. Check a downloaded package before loading it:

```powershell
(Get-FileHash online-pet-adoption.tar.gz -Algorithm SHA256).Hash.ToLower()
Get-Content online-pet-adoption.tar.gz.sha256
```

The two hashes must match. After `docker load`, the image ID must match
`image-id.txt`:

```powershell
docker image inspect --format '{{ .Id }}' $image
```

Artifacts are kept for 90 days. Downloading one requires a GitHub account with
read access to the repository. Only packages from pushes to main carry a SHA
that exists in main's history. Pull request runs build from a temporary merge
commit, so their packages are not rollback targets.

## 3. Deployment Instructions

Requirements: Docker and a downloaded release artifact.

Back up the data volume first (section 7) if it already exists.

Load the image:

```powershell
docker load -i online-pet-adoption.tar.gz
```

Set the image reference to the name and SHA printed by Docker:

```powershell
$image = "online-pet-adoption:REPLACE_WITH_SHA"
```

Create persistent storage and start the application:

```powershell
docker volume create pet-adoption-data
docker run -d --rm --name pet-adoption -p 127.0.0.1:8080:8080 -v pet-adoption-data:/app/App_Data $image
```

Open http://localhost:8080 in a browser.

## 4. Health Check

Visit http://localhost:8080/health.

Expected response: Healthy.

Verify the animal catalog and application workflow.

## 5. Rollback Procedure

1. Back up the data volume (section 7) before changing anything.
2. Select the previous compatible package (section 6).
3. Stop the unsuccessful deployment: `docker stop pet-adoption`.
4. Load the previous image if it is not already available.
5. Start the previous image using the same persistent volume.
6. Check the health endpoint and existing application records.

Do not delete the data volume during rollback.

## 6. Selecting the Previous Package

A previous release is compatible when it uses the same data format as the
current one. The format is recorded in `data-format-version.txt`. An older
format can misread stored data or drop fields when it saves.

| Format | Introduced by | Stored data |
|---|---|---|
| 3 or lower | K-04, K-06B, K-05 | Applications, history and reviewer |
| 4 | K-06A (merge `c7f8826`) | Adds the Closed status and closure reasons |
| 5 | K-17 (CR-02) | Adds `applications.closures.json` with the animals that are temporarily closed |
| 6 | K-18 (CR-03) | Adds the Cancelled status for a cancelled placement |

Format 5 reads format 4 data without a migration: a missing closure file means that
no animal is closed. The other direction is not safe. A format 4 release would ignore
the closure file and accept applications for a closed animal.

Format 6 reads format 5 data without a migration: older data has no Cancelled
applications. A format 5 release cannot show the Cancelled status, so rollback
does not select packages with format 5 or lower.

Commits from before `data-format-version.txt` count as format 4 if they
contain K-06A and as older otherwise.

Increase the number in the same pull request as any change that an older
release could not read or would lose on save. A release with a new format has
no compatible previous package: CI then reports a warning instead of a rollback
rehearsal, and rolling it back means restoring the backup made before it was
deployed (section 7).

### Refusal of a newer data format

Since K-27 a release writes its format into `data-format.txt`, next to
`applications.json`, before it saves data. At start it reads that file:

| `data-format.txt` | Result |
|---|---|
| Missing (data from before K-27, or no data yet) | Starts and reads the data |
| Same or lower format | Starts and reads the data. The next save records its own format |
| Higher format | Does not start. The log says which format the data uses and which this release reads |
| Not a number | Does not start |

The data is not changed when a release refuses it. Start a release that reads
that format, or restore the backup made before the newer release was deployed
(section 7). The application's format (`DataFormat.Current`) and
`data-format-version.txt` must match, and a test checks this.

Releases from before K-27 ignore `data-format.txt`. They cannot refuse newer
data themselves, so the package selection above is what keeps them away from
it. The marker does not change the stored data, so the format stays 6.

To select a package, run the same script CI uses from an up-to-date clone:

```powershell
git switch main
git pull
python scripts/select_rollback_package.py --repo Erbangurcan/OnlinePetAdoption
```

It walks back through main, skips commits with another data format and
expired or missing packages, and prints the artifact name and run ID of the
newest usable package. Download it from that run's page in GitHub Actions while
signed in, or with the GitHub CLI:

```powershell
gh run download RUN_ID -n online-pet-adoption-SHA
```

If no compatible package is available, rebuild one from the selected commit.
The rebuilt image contains the same code but is not byte-identical, because the
base images may have been updated:

```powershell
git switch --detach SHA
docker build --label "org.opencontainers.image.revision=SHA" -t "online-pet-adoption:SHA" .
git switch main
```

## 7. Data Backup and Restore

Back up the volume into a `backup` folder before every deployment or rollback.
`$image` can be any release image, because only its shell is used:

```powershell
New-Item -ItemType Directory -Force backup
docker run --rm --user root -v pet-adoption-data:/from:ro -v "${PWD}\backup:/to" --entrypoint sh $image -c "cp -a /from/. /to/"
```

To restore, copy the backup into a new volume and start the release that wrote
it on that volume:

```powershell
docker volume create pet-adoption-data-restored
docker run --rm --user root -v pet-adoption-data-restored:/app/App_Data -v "${PWD}\backup:/from:ro" --entrypoint sh $image -c "cp -a /from/. /app/App_Data/ && chown -R app:app /app/App_Data"
```

Keep the original volume until the restored deployment has been verified.

## 8. Rollback Rehearsal

Before packaging, CI starts the new image on synthetic data marked with the
next format number. The step fails unless the release exits, logs the format
and leaves the marker unchanged.

CI runs the rehearsal on every push to main and every pull request, using
synthetic data:

1. `scripts/select_rollback_package.py` selects the previous compatible package
   from main and CI downloads it. If the package has a checksum file, CI checks
   it first. The image tag and its revision label must
   match the selected commit.
2. `scripts/rehearse_rollback.sh` stores an approval by staff and an application
   closed with a reason, and backs up the volume.
3. It deploys the current image, then a broken deployment with the wrong port.
4. It rolls back to the previous image on the same volume and checks that the
   stored records are shown, a second application for the adopted animal is
   refused, and the reviewer and closure reason are still stored after the
   previous release saves a new application.
5. It restores the backup into a new volume and checks that the previous image
   reads it.

## 9. Evidence

- [K-08 Issue](https://github.com/Erbangurcan/OnlinePetAdoption/issues/9)
- [Pull Request #17](https://github.com/Erbangurcan/OnlinePetAdoption/pull/17)
- [Docker packaging commit](https://github.com/Erbangurcan/OnlinePetAdoption/commit/436110d)
- [Successful packaging and deployment](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50176590184)
- [Rollback commit](https://github.com/Erbangurcan/OnlinePetAdoption/commit/2797d33)
- [Rollback verification](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50178468645) (first rehearsal, on the K-08 branch)
- [K-08B assessment and rollback on main](https://github.com/Erbangurcan/OnlinePetAdoption/issues/19)

## 10. Remaining Release Verification

- Independent setup attempt by another team member.
- Final release verification after remaining features are integrated.
