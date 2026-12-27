# K-11 - Independent Setup

## 1. Summary

| Item | Record |
|---|---|
| Card | [K-11, issue #23](https://github.com/Erbangurcan/OnlinePetAdoption/issues/23) |
| Date | 2026-12-20 |
| Performed by | Anıl Güler, with AI assistance (Claude ran the commands and recorded the output on Anıl's computer) |
| Release revision | `a1ba9e1` (main after the K-08B merge, PR #28) |
| Guide followed | [README](../README.md) sections 7 to 9, [DeploymentAndRollback.md](DeploymentAndRollback.md) section 3 |
| Data | Synthetic only: `applicant-001`, `applicant-002`, staff account `staff001` with a throwaway access code |
| Result from source | **Passed** without errors on the first attempt |
| Result from package | **Blocked**: Docker is not installed on the test computer (section 5) |

## 2. Environment

| Item | Value |
|---|---|
| Operating system | Windows 10 Pro 22H2 (10.0.19045) |
| Shell | Windows PowerShell 5.1 |
| Git | 2.56.1.windows.2 |
| .NET SDK | 10.0.405 |
| Docker | Not installed |

Isolation:

- A new, empty folder for the clone.
- An empty NuGet package cache for this attempt only, set with
  `$env:NUGET_PACKAGES` to a folder inside the empty folder, so package restore
  ran as on a new computer.
- Git and the .NET SDK were already installed on this computer, on
  2026-12-16 with `winget install --id Git.Git` and
  `winget install --id Microsoft.DotNet.SDK.10`. Their installation was not
  repeated.
- The staff access code was set only for the PowerShell session of this attempt.

## 3. Steps and Results from Source

Commands were copied from the README and run in PowerShell, in the clean folder.

| # | Command | Result | Time |
|---|---|---|---|
| 1 | `git clone https://github.com/Erbangurcan/OnlinePetAdoption.git` then `cd OnlinePetAdoption` | Cloned `a1ba9e1` | 1 s |
| 2 | `dotnet build src/OnlinePetAdoption.Web` | Build succeeded, 0 warnings, 0 errors. 14 packages restored into the empty cache | 7 s |
| 3 | `dotnet test tests/OnlinePetAdoption.Tests --configuration Release` | 32 passed, 0 failed, 0 skipped | 14 s |
| 4 | `$env:Staff__Accounts__staff001 = "..."` (README, Staff review) | Set for this session only | - |
| 5 | `dotnet run --project src/OnlinePetAdoption.Web --no-launch-profile --urls http://127.0.0.1:5087` | Application started | - |
| 6 | Open http://127.0.0.1:5087/health | `Healthy`, 6 s after starting the command | - |
| 7 | Open http://127.0.0.1:5087 | Catalog shows Milo (Available), Luna (Unavailable) and Hazel (Available). Only Milo and Hazel have an Apply link | - |

Additional checks with synthetic data:

| Check | Result |
|---|---|
| Submit `applicant-001` and `applicant-002` for Milo | Both receipts show Submitted |
| Open /staff without signing in | Redirected to the staff sign-in page |
| Sign in as `staff001` and approve `applicant-001` | Approved by staff001 |
| Competing application `applicant-002` | Closed, with the reason "Closed because this animal was adopted." on the receipt and the staff page |
| Catalog after the approval | Milo shows Adopted and has no Apply link |
| Stored data | Two applications in `src/OnlinePetAdoption.Web/App_Data/applications.json` |
| Clone after the attempt | `git status` clean: the data folder is ignored by Git |

The application was stopped by ending the `dotnet run` process. The README does
not say how to stop it. Ctrl + C in the same window is the usual way.

## 4. Findings and Guide Corrections

| ID | Finding | Correction |
|---|---|---|
| S-01 | README section 7 said "Placement and closing competing applications are not implemented yet". K-06A implemented both, and the attempt confirmed them. Sections 5, 6, 8 and 10 were also out of date. | Updated in this PR. |
| S-02 | README section 9 gave the data file as `App_Data/applications.json`, which reads like the repository root. With the documented `dotnet run` command it is created under `src/OnlinePetAdoption.Web/App_Data`. | Updated in this PR. |
| S-03 | The README does not say how to stop the application. | Added: press Ctrl + C. |
| S-04 | On Windows, cloning into a deeply nested folder failed on 2026-12-16 with `Filename too long` while the K-04 review was being prepared. A short folder path worked. This attempt used a short path and did not hit the problem. | Added a Windows note to the README. |
| S-05 | The README shows commands in `bash` blocks. All of them also ran unchanged in Windows PowerShell 5.1. | No change needed. |
| S-06 | The Kanban board link in README section 11 returns 404 when not signed in. It is probably visible to project members only. | Not changed. To confirm with Erban. |
| S-07 | Docker is required for the package route but is not listed in the README prerequisites. | Added to the README prerequisites, marked as needed for the package route only. |

## 5. Blocker: Package Route

[DeploymentAndRollback.md](DeploymentAndRollback.md) section 3 starts with
`docker load -i online-pet-adoption.tar.gz`. Docker is not installed on the test
computer, so this route could not be attempted. Downloading the package also
needs a GitHub account with read access, as recorded in K-08B.

The CI run of the same revision covers this route on Linux: the image is built,
deployed, health-checked and used in the rollback rehearsal
([run 50649294866](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50649294866)).
That run is not an independent setup.

Retest plan:

1. Install Docker Desktop for Windows (needs administrator rights, WSL 2 and a
   restart), or use another team member's computer that already has Docker.
2. Sign in to GitHub and download `online-pet-adoption-<SHA>` for the release
   revision from its successful push run on main.
3. Follow DeploymentAndRollback.md sections 3 and 4 in a new data volume, then
   record the results in this document as section 6.
4. Also try the backup and restore commands in section 7 of that document.

K-27 turns this plan into a checklist for the release package:
[Release.md](Release.md), section 5.

## 6. Evidence

- Release revision: [a1ba9e1](https://github.com/Erbangurcan/OnlinePetAdoption/commit/a1ba9e1)
- CI for the release revision: [run 50649294866](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50649294866)
- This document and the README corrections: pull request for K-11 (linked on issue #23)
