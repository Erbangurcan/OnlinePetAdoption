# K-27 - Release v1.0.0

## 1. Summary

| Item | Record |
|---|---|
| Card | [K-27, issue #55](https://github.com/Erbangurcan/OnlinePetAdoption/issues/55) |
| Tag | [`v1.0.0`](https://github.com/Erbangurcan/OnlinePetAdoption/releases/tag/v1.0.0), annotated, on `c04b65e`. GitHub Release published on 2026-12-27 |
| Release revision | [`c04b65e`](https://github.com/Erbangurcan/OnlinePetAdoption/commit/c04b65e98dd35519fd4125c8878afa699e842d52) (main after K-25, PR #66) |
| CI run of the revision | [run 52120563195](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/52120563195), push to main, all steps passed |
| Package | `online-pet-adoption-c04b65e98dd35519fd4125c8878afa699e842d52`, 92.6 MB. Artifact digest `sha256:d8d7d9578d623dc852e437237fadcaf9c47c840b040f18c794e60cd87420267e` |
| SHA-256 of `online-pet-adoption.tar.gz` | `ead64aceec7afa1f3ed9dd98528175382b22322fb3b021244fdbec26bcebf88c` |
| Image | `online-pet-adoption:c04b65e98dd35519fd4125c8878afa699e842d52` |
| Image ID | `sha256:6faa9cdacea09be41c63e98c095f4614b5bf445baf3917d400c6fd40cda21c72` |
| Data format | 6 |
| Regression on the revision | 96/96 passed locally. The CI test step passed (section 4) |
| Independent package setup | Done by Erban Gürcan on 27 and 28 December 2026. All checks passed. Full log review and final cleanup not verified (section 5.9) |

The release revision is the merge of K-25, because PR #66 was the last change
to Razor pages, CSS and tests. The tag must point at the revision that CI and
the regression tested. Later merges that change documentation only do not
change the tested code.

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
   git tag -a v1.0.0 c04b65e98dd35519fd4125c8878afa699e842d52 -m "Online Pet Adoption v1.0.0"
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
git switch --detach c04b65e98dd35519fd4125c8878afa699e842d52
dotnet test tests/OnlinePetAdoption.Tests -c Release
```

| Item | Result |
|---|---|
| Revision | `c04b65e`, run on 2026-12-27 in a clean worktree |
| .NET SDK | 10.0.405 (CI: the SDK installed by `actions/setup-dotnet`) |
| Tests | 96 passed, 0 failed, 0 skipped |
| CI run tests | Step "Run xUnit tests" passed in run 52120563195 |

## 5. Independent Package Setup

A team member other than Anıl does this, on a computer with Docker Desktop,
with synthetic data only. Commands are for Windows PowerShell. Use a new empty
folder and new volume names, so no earlier data is used.

### 5.1 Download and check the package

1. Sign in to GitHub, open the CI run from section 1 and download
   `online-pet-adoption-c04b65e98dd35519fd4125c8878afa699e842d52`. Extract it into the empty folder.
2. Check the file:

   ```powershell
   (Get-FileHash online-pet-adoption.tar.gz -Algorithm SHA256).Hash.ToLower()
   Get-Content online-pet-adoption.tar.gz.sha256
   ```

   Both must show the SHA-256 from section 1.

3. Load the image and check its ID:

   ```powershell
   docker load -i online-pet-adoption.tar.gz
   $image = "online-pet-adoption:c04b65e98dd35519fd4125c8878afa699e842d52"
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

Performed by Erban Gürcan, who is not the release author. Reported on
[PR #70](https://github.com/Erbangurcan/OnlinePetAdoption/pull/70#issuecomment-8147763648)
and recorded here as reported. Terminal output for 5.5 is in
[K27-independent-setup.md](evidence/K27-independent-setup.md).

| Item | Result |
|---|---|
| Performed by, date | Erban Gürcan, 27 December 2026. 5.5 repeated on 28 December 2026 |
| Operating system, Docker version | Windows with WSL 2, Docker Engine 29.10.2. Docker was installed for this attempt |
| 5.1 SHA-256 and image ID match | Passed. SHA-256 of the downloaded archive `ead64ace…bf88c` and image ID `sha256:6faa9cda…1c72` match section 1 |
| 5.3 health, data, logs | Passed: `Healthy`. Milo and Hazel available, Luna unavailable. `applicant-001` Approved, `applicant-002` Closed with "Closed because this animal was adopted.", Milo Adopted. Logs: a search for the access code found nothing. **Not verified:** the full startup log was not kept, so no complete log review |
| 5.4 backup | Passed: `applications.json` (646 bytes, both applications with history) and `data-format.txt` with `6` |
| 5.5 newer format refused, marker unchanged | Passed: exit code 139, `IncompatibleDataFormatException` with "The stored data uses format 7, but this release reads format 6 or older", marker still `7` |
| 5.6 rollback and back to the release | Passed. Previous package `online-pet-adoption-41af0a7fe38d9254d56eed20bc9776ad16cffcdd` ([run 52117678293](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/52117678293), format 6), its SHA-256 `dd5eb02c…cc1f7` matched CI. On the same volume: `Healthy`, the receipts unchanged, Milo Adopted. Back on the release: `Healthy`, Milo Adopted |
| 5.7 restore | Passed: new volume from the backup, `Healthy`, both receipts unchanged |
| 5.8 reset | **Not verified** after the repeated 5.5 test. Only synthetic data was used |
| Problems and corrections to this guide | No application defect found. Docker had to be installed first. Exit code 139 is recorded as reported. The guide only requires a code other than 0 |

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

Revision: c04b65e98dd35519fd4125c8878afa699e842d52
CI run: https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/52120563195
Package: online-pet-adoption-c04b65e98dd35519fd4125c8878afa699e842d52 (CI artifact, kept for 90 days)
SHA-256 of online-pet-adoption.tar.gz: ead64aceec7afa1f3ed9dd98528175382b22322fb3b021244fdbec26bcebf88c
Image ID: sha256:6faa9cdacea09be41c63e98c095f4614b5bf445baf3917d400c6fd40cda21c72
Data format: 6

Verification: docs/FinalVerification.md, docs/FaultInjection.md,
docs/Release.md. Deployment and rollback: docs/DeploymentAndRollback.md.
```
