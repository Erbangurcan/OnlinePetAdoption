# K-27 - Release v1.0.0

## 1. Summary

| Item | Record |
|---|---|
| Card | [K-27, issue #55](https://github.com/Erbangurcan/OnlinePetAdoption/issues/55) |
| Tag | `v1.0.0` (not created yet) |
| Release revision | To be recorded: main after K-25 (PR #66) is merged |
| CI run of the revision | To be recorded: the push run on main for that revision |
| Package | `online-pet-adoption-<SHA>` from that run |
| SHA-256 of `online-pet-adoption.tar.gz` | To be recorded from the run's job summary |
| Image ID | To be recorded from the run's job summary |
| Data format | 6 |
| Regression on the revision | To be recorded (section 4) |
| Independent package setup | To be recorded by a team member other than Anıl (section 5) |

The release can only be tagged after K-25 is merged, because PR #66 changes
Razor pages, CSS and tests. The tag must point at the revision that CI and the
regression tested.

## 2. Release Steps

1. Merge the last change into main. After that, merge only documentation until
   the tag is created.
2. Wait for the push run on main for the new revision. Every step must pass:
   tests, health check, refusal of a newer data format, packaging, upload and
   rollback rehearsal.
3. Copy the package table from the run's job summary into section 1.
4. Run the regression on that revision (section 4).
5. Create the tag on that revision and push it. The tag does not start CI.

   ```powershell
   git fetch origin
   git tag -a v1.0.0 SHA -m "Online Pet Adoption v1.0.0"
   git push origin v1.0.0
   ```

6. On GitHub, open Releases, choose Draft a new release, select `v1.0.0` and
   publish it with the text in section 7. Release assets are not uploaded: the
   package stays a CI artifact, and the release links to the run.
7. A team member other than Anıl follows section 5 with the downloaded package
   and records the result.

## 3. Verified Before the Tag

| Requirement | Evidence |
|---|---|
| Final regression, coverage and NFR results | [FinalVerification.md](FinalVerification.md) (K-24, on `aceaf98`) |
| Controlled fault injection | [FaultInjection.md](FaultInjection.md) (K-23) |
| Acceptance | K-25, PR #66 |
| Refusal of a newer data format | `DataFormatTests` and the CI step "Check refusal of a newer data format" (K-27, PR #69). [DeploymentAndRollback.md](DeploymentAndRollback.md), section 6 |
| Package checksum and image ID | CI step "Package Docker image" (K-27, PR #69) |
| Rollback to the previous compatible package | CI step "Rehearse rollback" on every push to main. [DeploymentAndRollback.md](DeploymentAndRollback.md), section 8 |

K-24 tested `aceaf98`. PR #69 and PR #66 changed executable code after that,
so section 4 repeats the regression on the release revision.

## 4. Regression on the Release Revision

```powershell
git switch --detach SHA
dotnet test tests/OnlinePetAdoption.Tests -c Release
```

| Item | Result |
|---|---|
| Revision | To be recorded |
| .NET SDK | To be recorded (`dotnet --version`) |
| Tests | To be recorded |
| CI run tests | To be recorded |

## 5. Independent Package Setup

A team member other than Anıl does this, on a computer with Docker Desktop,
with synthetic data only. Commands are for Windows PowerShell. Use a new empty
folder and new volume names, so no earlier data is used.

### 5.1 Download and check the package

1. Sign in to GitHub, open the CI run from section 1 and download
   `online-pet-adoption-<SHA>`. Extract it into the empty folder.
2. Check the file:

   ```powershell
   (Get-FileHash online-pet-adoption.tar.gz -Algorithm SHA256).Hash.ToLower()
   Get-Content online-pet-adoption.tar.gz.sha256
   ```

   Both must show the SHA-256 from section 1.

3. Load the image and check its ID:

   ```powershell
   docker load -i online-pet-adoption.tar.gz
   $image = "online-pet-adoption:SHA"
   docker image inspect --format '{{ .Id }}' $image
   Get-Content image-id.txt
   ```

### 5.2 Configure and start

Choose a demo access code of your own. Do not write it in the record or the
repository.

```powershell
$env:Staff__Accounts__staff001 = "choose-a-demo-code"
docker volume create pet-adoption-release
docker run -d --name pet-adoption -p 127.0.0.1:8080:8080 -e Staff__Accounts__staff001 -v pet-adoption-release:/app/App_Data $image
```

`-e Staff__Accounts__staff001` passes the value from the PowerShell session
without writing it in the command.

### 5.3 Health, data and logs

| # | Check | Expected |
|---|---|---|
| 1 | Open http://localhost:8080/health | `Healthy` |
| 2 | Open http://localhost:8080 | Milo and Hazel available, Luna unavailable |
| 3 | Apply for Milo as `applicant-001` and `applicant-002` | Two receipts with Submitted |
| 4 | Sign in at http://localhost:8080/staff as `staff001` and approve `applicant-001` | Approved. `applicant-002` closed with a reason. Milo shows Adopted |
| 5 | `docker logs pet-adoption` | Startup messages, no errors. No access code in the log |
| 6 | `docker run --rm -v pet-adoption-release:/d --entrypoint ls $image -l /d` | `applications.json` and `data-format.txt` |

### 5.4 Backup

```powershell
New-Item -ItemType Directory -Force backup
docker run --rm --user root -v pet-adoption-release:/from:ro -v "${PWD}\backup:/to" --entrypoint sh $image -c "cp -a /from/. /to/"
```

`backup` must hold `applications.json` and `data-format.txt` with `6`.

### 5.5 Refusal of a newer data format

Use a copy of the backup, so the release volume is not changed:

```powershell
docker volume create pet-adoption-newer
docker run --rm --user root -v pet-adoption-newer:/app/App_Data -v "${PWD}\backup:/from:ro" --entrypoint sh $image -c "cp -a /from/. /app/App_Data/ && echo 7 > /app/App_Data/data-format.txt && chown -R app:app /app/App_Data"
docker run --rm -v pet-adoption-newer:/app/App_Data $image
$LASTEXITCODE
docker run --rm -v pet-adoption-newer:/d --entrypoint cat $image /d/data-format.txt
```

Expected: the second command ends by itself with "The stored data uses format
7, but this release reads format 6 or older", the exit code is not 0, and the
marker still shows `7`.

### 5.6 Rollback to the previous package

1. The run's "Select previous compatible package" step names the previous
   package. Download it from its run and check it as in 5.1. Set
   `$previous = "online-pet-adoption:PREVIOUS_SHA"`.
2. Roll back on the same volume:

   ```powershell
   docker stop pet-adoption
   docker rm pet-adoption
   docker run -d --name pet-adoption -p 127.0.0.1:8080:8080 -e Staff__Accounts__staff001 -v pet-adoption-release:/app/App_Data $previous
   ```

3. Check that /health is `Healthy`, the receipts of `applicant-001` and
   `applicant-002` are unchanged, and Milo shows Adopted.
4. Start the release again on the same volume and repeat the checks:

   ```powershell
   docker stop pet-adoption
   docker rm pet-adoption
   docker run -d --name pet-adoption -p 127.0.0.1:8080:8080 -e Staff__Accounts__staff001 -v pet-adoption-release:/app/App_Data $image
   ```

### 5.7 Restore

```powershell
docker stop pet-adoption
docker rm pet-adoption
docker volume create pet-adoption-restored
docker run --rm --user root -v pet-adoption-restored:/app/App_Data -v "${PWD}\backup:/from:ro" --entrypoint sh $image -c "cp -a /from/. /app/App_Data/ && chown -R app:app /app/App_Data"
docker run -d --name pet-adoption -p 127.0.0.1:8080:8080 -e Staff__Accounts__staff001 -v pet-adoption-restored:/app/App_Data $image
```

The receipts from 5.3 must be shown.

### 5.8 Reset

Remove the container, the volumes and the access code. This deletes only the
synthetic data of this attempt:

```powershell
docker stop pet-adoption
docker rm pet-adoption
docker volume rm pet-adoption-release pet-adoption-newer pet-adoption-restored
Remove-Item Env:Staff__Accounts__staff001
```

### 5.9 Record

| Item | Result |
|---|---|
| Performed by, date | |
| Operating system, Docker version | |
| 5.1 SHA-256 and image ID match | |
| 5.3 health, data, logs | |
| 5.4 backup | |
| 5.5 newer format refused, marker unchanged | |
| 5.6 rollback and back to the release | |
| 5.7 restore | |
| Problems and corrections to this guide | |

## 6. Known Limits

- The package is a CI artifact. It is kept for 90 days and needs a GitHub
  account with read access to download.
- Releases from before K-27 do not read `data-format.txt`. Only package
  selection keeps them away from newer data.
- Overall line coverage depends on the .NET SDK version, because Razor
  generates the page code. Core coverage does not.

## 7. Release Text

```text
Online Pet Adoption v1.0.0

Revision: SHA
CI run: RUN_URL
Package: online-pet-adoption-SHA (CI artifact, kept for 90 days)
SHA-256: SHA256
Image ID: IMAGE_ID
Data format: 6

Verification: docs/FinalVerification.md, docs/FaultInjection.md,
docs/Release.md. Deployment and rollback: docs/DeploymentAndRollback.md.
```
