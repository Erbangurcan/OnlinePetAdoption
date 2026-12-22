# Defect Log

Each entry links the defect to its requirement, tests, code change and pipeline runs.

## DEF-01 | Closed application shown without reason and in the available style

| Field | Record |
|---|---|
| Date | 2026-12-18 |
| Reported by | Ayça, while preparing K-09 (#18) |
| Fixed by | Efe (author of K-06A) |
| Requirement | SR-11 |
| Symptom | The receipt of an application closed by a placement showed only "Closed". The status label used the green "available" style. The staff page used the same style. |
| Discovery method | Manual walkthrough of two competing applications before writing the K-09 tests |
| Affected behavior | Applicants could not tell a closure after adoption from other outcomes. Closed looked like an open case. |
| Root cause | K-06A stored the closure reason but tested it only at service level. The views were not updated: they printed the status only and treated Rejected as the single closed status. |
| Classification | Logic (presentation of a new state), missed acceptance check |
| Severity | Medium: no data was wrong, but the user-facing result contradicted SR-11 |
| Corrective action | Show the reason on the receipt and in the staff history. Use the closed style for Rejected and Closed. PR #20 |
| Regression evidence | Cycle 1: Red `8c7ab81` failed in [run 24](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50382640254) (1 failed, 29 passed), Green `699565c` passed in [run 25](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50382941771). Cycle 2: Red `6ff151f` failed in [run 26](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50383369149) (1 failed, 30 passed), Green `37dc266` passed in [run 27](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50383608208). Tests: `Receipt_ForApplicationClosedByPlacement_ShowsReasonAsClosed`, `StaffPage_ForApplicationClosedByPlacement_ShowsReasonAsClosed` |
| Lesson and prevention | A new status or stored field needs a web-level acceptance check for every page that shows it. Proposed for the team review checklist: "For a new status or field, check the receipt and the staff page." |

## DEF-02 | Applicant ID length counted surrounding spaces

| Field | Record |
|---|---|
| Date | 2026-12-22 |
| Reported by | Ayça, while writing the SR-03 boundary tests for K-16 (#33) |
| Fixed by | Ayça. Rule confirmed by Efe on [#33](https://github.com/Erbangurcan/OnlinePetAdoption/issues/33#issuecomment-7966739791) |
| Requirement | SR-03 |
| Symptom | An applicant ID of 64 characters with a space on each side was rejected with "Use at most 64 characters.", although the stored ID would have been exactly 64 characters. The form's `maxlength="64"` also counted the spaces, so the browser could cut the end of a padded ID. |
| Discovery method | Code reading while adding boundary tests: the length check ran on the raw input, but the ID was saved after `Trim()` |
| Affected behavior | A valid ID could be refused, or silently shortened in the browser, when it was typed or pasted with surrounding spaces |
| Root cause | Validation (`[StringLength(64)]` and the form `maxlength`) and storage (`Trim()` before saving) used different values for the same ID |
| Classification | Logic (boundary condition), missing boundary test |
| Severity | Low: no wrong data was stored, but a valid input was refused |
| Corrective action | Trim the ID when it is bound and check the 1-64 limit on the trimmed value. Remove `maxlength` from the form. PR #38 |
| Regression evidence | Red `91da8dd` failed in [run 55](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51166803141) (2 failed, 40 passed), Green `54b3d85` passed in [run 56](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51167137659), Refactor `185d736` passed in [run 57](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51168085505). Tests: `Submit_With64CharactersAndASpaceOnEachSide_IsStoredAs64Characters`, `ApplicationForm_DoesNotLimitRawInputTo64Characters`, `Submit_WithInvalidApplicantId_ShowsErrorAndStoresNothing`. Record: [K-16](tdd/K-16.md) |
| Lesson and prevention | When input is normalized before saving, validate the normalized value. Boundary tests should include the limit with surrounding spaces. |
