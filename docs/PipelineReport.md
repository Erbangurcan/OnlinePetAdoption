# K-19 - CI Test Reporting and Pipeline Failure Analysis

- Card: [K-19, issue #46](https://github.com/Erbangurcan/OnlinePetAdoption/issues/46). Owner: Anıl Güler
- Workflow: [`.github/workflows/ci.yml`](../.github/workflows/ci.yml), one job named `verify`
- State described here: 24 December 2026

## 1. Toolchain

```mermaid
flowchart LR
    A[Pull request or push to main] --> B[Build]
    B --> C[Script tests]
    C --> D[xUnit tests]
    D --> E[Web host health check]
    E --> F[Docker image and test deployment]
    F --> G[Upload package]
    G --> H[Rollback rehearsal]
    D -. passed or failed .-> R[Test summary, annotations and result file]
```

| Tool | Used for | Result to look at |
|---|---|---|
| GitHub Projects and Issues | Cards, acceptance criteria | Card linked from the pull request |
| Git and pull requests | Change, review and history | Approval on the pull request |
| GitHub Actions | Runs every step below in order | `verify` check |
| .NET SDK, xUnit | Build and automated tests | `test-results-<SHA>` artifact (`.trx`) |
| `scripts/report_test_results.py` | Readable test report | Job summary and error annotations |
| Docker | Versioned package and test deployment | `online-pet-adoption-<SHA>` artifact |
| `scripts/select_rollback_package.py`, `scripts/rehearse_rollback.sh` | Rollback check | [Deployment and Rollback](DeploymentAndRollback.md) |

## 2. Test Reporting

Before K-19, a failed run showed only "Process completed with exit code 1" as
its annotation. The failing test had to be found in the log, and no result file
was kept. Now every run that reaches the xUnit step provides, also when tests fail:

- a job summary with total, passed, failed and skipped counts, and the message
  and stack trace of each failed test
- one error annotation for each failed test
- the raw `.trx` file as the artifact `test-results-<SHA>`

A result file that is missing, unreadable or without any executed test fails
the job, so a run that tested nothing cannot pass. If the run stops before
xUnit starts, for example on a build error, there are no test results to
report and the log shows the cause.

The report script has its own tests in `scripts/test_report_test_results.py`.
The first Red output is in [K-19-red.txt](tdd/K-19-red.txt). A trial with a real
xUnit failure then showed that the script stopped on the arrow in the message
when the console did not use UTF-8. A test for that was added before the fix.

To see the same report locally:

```powershell
dotnet test tests/OnlinePetAdoption.Tests --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory TestResults
python scripts/report_test_results.py TestResults/test-results.trx
```

## 3. Failed Checks Stop Packaging and Deployment

All steps are in one job. A step runs only if every earlier step passed, except
the two reporting steps, which cannot turn a failed job green. K-19 also moved
the script tests before the packaging steps. They used to run after the upload.

These are real failures from the project history.

| Run | Failed step | Cause | Packaging and deployment | Fix |
|---|---|---|---|---|
| [48564743047](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/48564743047), 10 December, push to `main` | Restore test packages | `ad816fa` added the test steps to the workflow, but the test project was not on `main` yet (MSB1009, recorded on [#2](https://github.com/Erbangurcan/OnlinePetAdoption/issues/2)) | Not part of the workflow yet. All later steps were skipped. | PR #1 added the test project. [Run 48637303051](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/48637303051) passed. |
| [51166803141](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51166803141), 22 December, PR #38 | Run xUnit tests | TDD Red commit `91da8dd` for DEF-02: 2 failed, 40 passed | Skipped. The run has no artifact. | `54b3d85`. [Run 51167137659](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51167137659) passed. |
| [50639758831](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50639758831), 20 December, PR #28 | Rehearse rollback | See below | Already done: the rehearsal needs the package. | `9020c25`. [Run 50640408970](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50640408970) passed. |

### Analysis of the rollback rehearsal failure

- **Symptom:** the rehearsal step ended with exit code 1 on the GitHub runner.
- **Cause:** the backup was copied as root with `cp -a`, which also gave the
  backup folder the owner of the volume. The runner user could not delete it,
  and the failed cleanup became the result of the step.
- **Fix:** `9020c25` hands the backup to the user running the script, and a
  cleanup error no longer changes the result.
- **Remaining risk and control:** this run failed after uploading its package,
  so an artifact alone does not prove a successful run. The rollback selector
  therefore accepts only packages from successful push runs on `main`
  (`6c0e66f`, with regression tests).

## 4. Review and CI Gates

| Gate | Evidence | Result |
|---|---|---|
| CI | The public branch data of `main` lists `verify` as a required check, enforced for everyone. The last commit of all 26 merged pull requests passed it. | Enforced by GitHub |
| Review | GitHub shows "At least 1 approving review is required to merge this pull request" on open pull requests, for example #58. All 26 merged pull requests were approved by another member. | Enforced by GitHub |
| Approval after new commits | 25 of the 26 approvals were given on the last commit. PR #15 received one more commit (`c6a178c`) after its approval and was merged. | Not checked |

The review settings are visible only to the repository owner. Whether a new
commit dismisses an older approval could not be checked from outside, and
PR #15 suggests that it did not at that time. The owner can confirm it in the
protection rule for `main`.

## 5. Secrets

- The workflow defines no secret of its own. It uses only the automatic
  `github.token`, limited to reading contents and actions.
- The token is not kept in the checkout (`persist-credentials: false`).
- The test and rehearsal data are synthetic. Staff access codes in tests are
  test values, and a deployment gets its codes from its own configuration.
- `.dockerignore` keeps `.env` files, logs and stored data out of the image.
- Test messages are escaped in the report, so they cannot run workflow commands.
- Result files contain test names, messages, paths and the runner's name. Tests
  must therefore never use real personal data or real access codes.

## 6. AI Assistance

AI assistance (Claude) was used to write the report script, its tests and this
document, and to collect the run data from the public GitHub API.
