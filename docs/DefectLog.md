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

## DEF-03 | Main pipeline failed because the test project was not on main

| Field | Record |
|---|---|
| Date | 2026-12-10 |
| Reported by | GitHub Actions ([run 2](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/48564743047)), recorded by Erban on [#2](https://github.com/Erbangurcan/OnlinePetAdoption/issues/2#issuecomment-7602132915) |
| Fixed by | Erban, [PR #1](https://github.com/Erbangurcan/OnlinePetAdoption/pull/1) |
| Requirement | Kickoff working agreement: Done needs CI to succeed (K-02) |
| Symptom | The push of `ci.yml` to `main` (`ad816fa`, 10 Dec 17:11) failed at "Restore test packages" with MSB1009: the project file did not exist. |
| Discovery method | Automatic: the first pipeline run on `main` |
| Affected behavior | `main` stayed red for 6 hours (17:11 to 23:12). No product code was affected, but no change could be verified in that time. |
| Root cause | The workflow and the test project it restores were changed in different places. The workflow reached `main` directly while the xUnit project was still on the PR #1 branch. |
| Classification | Build and integration (configuration out of step with the code) |
| Severity | High for the pipeline, none for users |
| Corrective action | Merge the xUnit project with PR #1. The workflow also runs on pull requests to `main`, so a pipeline change is checked before it is merged. |
| Regression evidence | Post-merge [run 5](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/48637303051) passed on `0dd0a60`. Every later `main` run restores the same project. |
| Lesson and prevention | Change a pipeline and the files it uses in the same PR, and let the PR run prove it before merging. |

## DEF-04 | README described behavior and paths that were no longer true

| Field | Record |
|---|---|
| Date | 2026-12-20 |
| Reported by | Anıl, during the independent setup in K-11 ([#23](https://github.com/Erbangurcan/OnlinePetAdoption/issues/23), findings S-01 and S-02 in [IndependentSetup.md](IndependentSetup.md)) |
| Fixed by | Anıl, [PR #30](https://github.com/Erbangurcan/OnlinePetAdoption/pull/30). The same class of error in the WIP limits was fixed in [PR #41](https://github.com/Erbangurcan/OnlinePetAdoption/pull/41) on 22 Dec. |
| Requirement | Kickoff Done policy: "documentation is current". Setup guide used by K-11 |
| Symptom | The README said placement and closing competing applications were not implemented, two days after K-06A had merged them. It gave the data file as `App_Data/applications.json`, which reads like the repository root, while `dotnet run` creates it under `src/OnlinePetAdoption.Web/App_Data`. |
| Discovery method | Following the README step by step in an empty folder |
| Affected behavior | A new developer or reviewer would look in the wrong place for data and would not expect placement to work |
| Root cause | K-06A changed behavior without updating the README, and the review did not check documentation. The Done policy names "documentation is current", but nothing in the review prompts for it. |
| Classification | Documentation (out of date after a behavior change) |
| Severity | Low to medium: no wrong data, but a misleading setup guide |
| Corrective action | README sections 5 to 10 corrected in PR #30. WIP limits corrected in PR #41. |
| Regression evidence | No automated check. The setup was repeated from the corrected README in K-11 and passed (32/32 tests, `/health` healthy). |
| Lesson and prevention | A PR that changes behavior, data location or process says which documents it updated, or why none needed it. |

## DEF-05 | K-12 report counted a draft pull request as Review

| Field | Record |
|---|---|
| Date | 2026-12-20 |
| Reported by | Efe, in the review of [PR #27](https://github.com/Erbangurcan/OnlinePetAdoption/pull/27) (changes requested 20 Dec 18:30) |
| Fixed by | Ayça, commit `02cc889`, approved by Efe on 22 Dec 22:20 |
| Requirement | K-12 ([#24](https://github.com/Erbangurcan/OnlinePetAdoption/issues/24)): report WIP and cycle time without inventing data |
| Symptom | The first version of [KanbanMetrics.md](KanbanMetrics.md) placed the K-03 PR in Review from 18 Dec 00:15, although it was a draft until 16:24. Review WIP was reported as 3 instead of 2, and the report concluded that the queue broke both the old and the new limit. |
| Discovery method | Peer review that checked the PR timeline against the report |
| Affected behavior | A wrong conclusion about the limit change in a decision document. Caught before merge. |
| Root cause | The report stated the rule "a draft enters Review when it is marked ready", but it was not applied to one PR. The figures were derived by hand from timelines and not cross-checked. |
| Classification | Analysis and documentation (rule not applied consistently) |
| Severity | Medium for the document, none for the product |
| Corrective action | Use the ready-for-review time for K-03 and recompute sections 3.1, 3.3, 4.1 and 4.3. |
| Regression evidence | No automated check. Efe's approval confirms the recomputed figures. This report recomputes all figures with a script from the same timelines. |
| Lesson and prevention | Derive figures with a script from the source data, and have the reviewer check at least one figure against the source. |
