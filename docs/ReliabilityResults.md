# K-15 | Reliability results

## 1. Summary

| Item | Record |
|---|---|
| Card | K-15 ([#32](https://github.com/Erbangurcan/OnlinePetAdoption/issues/32)) |
| Requirement | NFR-03: all successfully saved applications and decisions shall remain unchanged after ten controlled restarts |
| Date | 22 December 2026 |
| Performed by | Anıl Güler, with AI assistance (Claude ran the commands and recorded the output on Anıl's computer) |
| Revision | `main` at `daf2670`, plus the files added in this card. No production file was changed |
| Data | Synthetic only, in an isolated data folder. Staff account `staff-k15` with a throwaway access code |
| Result | **Passed.** Ten restarts in the automated test and ten real process restarts: no record, decision, history entry, timestamp, reviewer or reason changed |

## 2. Environment

| Item | Value |
|---|---|
| Operating system | Windows 10 Pro 22H2 (10.0.19045) |
| Shell | Windows PowerShell 5.1 |
| .NET SDK | 10.0.405 |
| Storage | JSON file `applications.json`, path set with `Adoptions__StoragePath` |

## 3. Stored records under test

One store holds every outcome the application supports. Two animals are used so
that a rejection and a placement can be checked together.

| Applicant ID | Animal | Action | Expected stored status | History | Reviewer and reason on the last entry |
|---|---|---|---|---|---|
| `k15-applicant-approved` | Milo | Approved by staff | Approved | Submitted, Approved | `staff-k15`, no reason |
| `k15-applicant-closed` | Milo | Closed by the placement | Closed | Submitted, Closed | `staff-k15`, "Closed because this animal was adopted." |
| `k15-applicant-rejected` | Hazel | Rejected by staff | Rejected | Submitted, Rejected | `staff-k15`, no reason |
| `k15-applicant-submitted` | Hazel | None | Submitted | Submitted | none |

The baseline is taken after these actions and before the first restart. The
test also checks that the stored values above are present and that each
history is in time order, so the comparison starts from a known state.

## 4. Automated test

`tests/OnlinePetAdoption.Tests/ApplicationReliabilityTests.cs`, test
`SavedApplicationsAndDecisions_AfterTenRestarts_StayUnchanged`.

The test starts the application in process on a temporary data folder, creates
the four records through the web pages, then stops and starts the application
ten times. After every start it checks:

- the stored file is byte for byte the same as the baseline
- the four applicant receipts are the same pages as the baseline
- the staff page, after signing in again, is the same as the baseline. Only the
  antiforgery token, which is new on every request, is ignored

After the last restart a new application for Milo is refused (409) and the
number of stored records does not change.

```powershell
dotnet test tests/OnlinePetAdoption.Tests --configuration Release
```

| Run | Result |
|---|---|
| New test alone | Passed |
| Full suite | 33 passed, 0 failed, 0 skipped (32 before this card) |

The test was written to check existing behavior, so it passed on its first
run. To confirm that it can fail, two faults were added to the application one
at a time, run against the test, and removed again:

| Temporary fault | Test result |
|---|---|
| Closing reasons are dropped when the store is loaded | Failed |
| The store is written back in a different layout on every start | Failed: "The stored file changed after restart 1." |

## 5. Process restarts

The automated test restarts the application inside the test process. To check
real restarts as well, the published application was run as its own process
and restarted ten times with [scripts/restart_check.ps1](../scripts/restart_check.ps1).
It creates the same four records over HTTP, stops the process, starts a new one
on the same data folder, waits for `/health` and compares SHA-256 hashes of the
stored file, the receipts and the staff page with the baseline.

```powershell
dotnet publish src/OnlinePetAdoption.Web --configuration Release -o <root>\app
powershell -ExecutionPolicy Bypass -File scripts\restart_check.ps1 -Root <root>
```

The process is stopped with `Stop-Process`, which ends it without a graceful
shutdown. That is a harder condition than a controlled stop.

| Restart | Process ID (old → new) | Healthy after | Records | Stored file | Receipts | Staff page |
|---|---|---|---|---|---|---|
| Baseline | 2044 | 604 ms | 4 | – | – | – |
| 1 | 2044 → 13256 | 576 ms | 4 | same | same | same |
| 2 | 13256 → 16016 | 578 ms | 4 | same | same | same |
| 3 | 16016 → 6148 | 575 ms | 4 | same | same | same |
| 4 | 6148 → 5496 | 563 ms | 4 | same | same | same |
| 5 | 5496 → 15620 | 567 ms | 4 | same | same | same |
| 6 | 15620 → 9384 | 592 ms | 4 | same | same | same |
| 7 | 9384 → 11316 | 564 ms | 4 | same | same | same |
| 8 | 11316 → 14216 | 570 ms | 4 | same | same | same |
| 9 | 14216 → 14980 | 574 ms | 4 | same | same | same |
| 10 | 14980 → 20100 | 568 ms | 4 | same | same | same |

After restart 10 a new application for Milo returned 409 and the store still
held 4 records. Result: 0 of 10 restarts changed data. The script was run a
second time from the repository copy and gave the same result.

## 6. Findings

| ID | Finding | Action |
|---|---|---|
| R-01 | No data loss or change was found. NFR-03 is met for the supported statuses. | Efe can mark NFR-03 as verified in Requirements.md, with this test as its verification method (K-03). |
| R-02 | Restarts in the middle of a write were not tested. The service writes to a temporary file and then replaces the store, which should leave either the old or the new file. | Not in the K-15 scope. Possible follow-up if the team wants it. |
| R-03 | Applications can only be closed by a placement today. Other closing reasons depend on K-07 (CR-02). | None. Re-run this check if CR-02 is implemented. |

## 7. AI assistance

Claude (Anthropic) wrote the test and the restart script, ran the checks and
drafted this document. Anıl reviewed the changes before committing.
