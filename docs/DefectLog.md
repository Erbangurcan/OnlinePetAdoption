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
