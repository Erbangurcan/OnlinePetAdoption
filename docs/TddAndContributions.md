# TDD and Individual Contribution Evidence

Card: K-26 ([#54](https://github.com/Erbangurcan/OnlinePetAdoption/issues/54)). Owner: Ayça.
Status: 25 December 2026, after K-17, K-18 and K-19 were merged (`main` at `aceaf98`).

## 1. Red/Green/Refactor cycles

Requirements follow the verification methods in [Requirements.md](Requirements.md). A cycle is listed when a commit that adds a failing test is followed by a commit that makes it pass. "Evidence" is the failing and passing output kept in the repository, a CI run on that revision, or both.

| # | Card | Requirement | Author | Test(s) | Red | Green | Refactor | Evidence |
|---|---|---|---|---|---|---|---|---|
| 1 | K-04 | SR-04 | Erban | `Submit_ForAvailableAnimal_SavesApplicationAsSubmitted` | `8f25845` | `0381859` | – | Red and Green commits |
| 2 | K-04 | UR-02, SR-02 | Erban | `Submit_ForUnavailableAnimal_RejectsWithoutSaving` | `96959bb` | `2062643` | None needed ([#3](https://github.com/Erbangurcan/OnlinePetAdoption/issues/3)) | Red and Green reports on [#3](https://github.com/Erbangurcan/OnlinePetAdoption/issues/3) |
| 3 | K-06B | UR-06, SR-12 | Erban | `ApplicationHistory_ShowsOneDatedSubmissionAfterRestart` | `ea824e0` | `702a3eb` | – | Red and Green commits |
| 4 | K-05 | SR-07 | Anıl | `Approve_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted` | `3800f4e` | `4f248a1` | None needed ([record](tdd/K-05.md)) | [Red](tdd/K-05-cycle1-red.txt), [Green](tdd/K-05-cycle1-green.txt) |
| 5 | K-05 | SR-11 | Anıl | `Reject_ByStaff_ChangesSubmittedApplicationToRejected` | `7ec329f` | `9408f79` | None needed | [Red](tdd/K-05-cycle2-red.txt), [Green](tdd/K-05-cycle2-green.txt) |
| 6 | K-05 | SR-08 | Anıl | `Approve_ForRejectedApplication_IsRefused` | `840ed25` | `58614a6` | None needed | [Red](tdd/K-05-cycle3-red.txt), [Green](tdd/K-05-cycle3-green.txt) |
| 7 | K-05 | SR-06, SR-07 | Anıl | Six web and service tests, among them `Decision_ByApplicant_IsRefusedWithoutDisclosingTheCase` | `2414e28` | `b785065` | None needed | [Red](tdd/K-05-cycle4-red.txt), [Green](tdd/K-05-cycle4-green.txt) |
| 8 | K-05 | SR-12 | Anıl | `Decision_ByStaff_AddsOneHistoryEntryWithTheReviewer`, `DecisionHistory_AfterRestart_NamesTheReviewerOnlyToStaff` | `4317c0e` | `f5bcac7` | None needed | [Red](tdd/K-05-cycle5-red.txt), [Green](tdd/K-05-cycle5-green.txt) |
| 9 | K-06A | SR-09 | Efe | `PlacementServiceTests` cycle 1 | `3baba82` | `086b19d` | – | [Red](tdd/K-06A-cycle1-red.txt), [Green](tdd/K-06A-cycle1-green.txt), [record](tdd/K-06A.md) |
| 10 | K-06A | SR-11 | Efe | cycle 2 | `da4cf66` | `f6e5584` | – | [Red](tdd/K-06A-cycle2-red.txt), [Green](tdd/K-06A-cycle2-green.txt) |
| 11 | K-06A | SR-10 | Efe | cycle 3 | `3fc05d5` | `9cc9584` | – | [Red](tdd/K-06A-cycle3-red.txt), [Green](tdd/K-06A-cycle3-green.txt) |
| 12 | K-06A | SR-09 | Efe | cycle 4 (web) | `9573d8d` | `c71be10` | `c1fdd39` | [Red](tdd/K-06A-cycle4-red.txt), [Green](tdd/K-06A-cycle4-green.txt) |
| 13 | DEF-01 | SR-11 | Efe | `Receipt_ForApplicationClosedByPlacement_ShowsReasonAsClosed` | `8c7ab81` | `699565c` | – | [Run 24](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50382640254) failed, [run 25](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50382941771) passed |
| 14 | DEF-01 | SR-11 | Efe | `StaffPage_ForApplicationClosedByPlacement_ShowsReasonAsClosed` | `6ff151f` | `37dc266` | – | [Run 26](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50383369149) failed, [run 27](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/50383608208) passed |
| 15 | K-08B | Rollback selection (K-08B) | Anıl | `test_skips_packages_from_runs_that_did_not_succeed` and two more | `6c7e4e8` | `6c0e66f` | – | [Red](tdd/K-08B-red.txt), [Green](tdd/K-08B-green.txt), [record](tdd/K-08B.md) |
| 16 | K-07 CR-01 | SR-04, T7 | Anıl | `Submit_SameApplicantWithSubmittedApplication_IsRefusedWithoutSaving` and four more | `85e6fdd` | `22519d9` | None needed ([record](tdd/K-07.md)) | [Red](tdd/K-07-CR-01-red.txt), [Green](tdd/K-07-CR-01-green.txt) |
| 17 | K-07 CR-04 | SR-04, T7 | Anıl | `Submit_ApplicantIdDifferingOnlyInCase_IsRefusedWithoutSaving`, web test | `bab1dc0` | `c5025c4` | None needed | [Red](tdd/K-07-CR-04-red.txt), [Green](tdd/K-07-CR-04-green.txt) |
| 18 | K-16 DEF-02 | SR-03 | Ayça | `Submit_With64CharactersAndASpaceOnEachSide_IsStoredAs64Characters`, `ApplicationForm_DoesNotLimitRawInputTo64Characters` | `91da8dd` | `54b3d85` | `185d736` | [Red](tdd/K-16-red.txt), [Green](tdd/K-16-green.txt), [Refactor](tdd/K-16-refactor.txt); runs [55](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51166803141) failed, [56](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51167137659) and [57](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51168085505) passed |
| 19 | K-17 CR-02 | CR-02, T8 | Efe | Closing and reopening an animal (service) | `d56869c` | `5dfee16` | `9069f21` (after cycle 21) | [Runs 84 and 85](tdd/K-17.md), failure output in [K-17-red.txt](tdd/K-17-red.txt) |
| 20 | K-17 CR-02 | CR-02 | Efe | Closure survives a restart, older data loads | `73055b3` | `8c22724` | | [Runs 86 and 87](tdd/K-17.md) |
| 21 | K-17 CR-02 | CR-02, T8 | Efe | Staff page close and reopen, applicant message | `77a502b` | `5712238` | | [Runs 88 and 89](tdd/K-17.md), refactor run 90 |
| 22 | K-18 CR-03 | CR-03 | Ayça | `PlacementCancellationServiceTests` (8 tests) | `4ca7753` | `350734d` | `e684455` (after cycle 23) | [Red](tdd/K-18-2.txt), [Green](tdd/K-18-3.txt); runs [107](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51777938835) failed, [108](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51778171756) passed; [record](tdd/K-18.md) |
| 23 | K-18 CR-03 | CR-03, T9 | Ayça | `PlacementCancellationWebTests` (4 tests) | `2523e90` | `8192c71` | | [Red](tdd/K-18-5.txt), [Green](tdd/K-18-6.txt), [Refactor](tdd/K-18-7.txt); runs [110](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51778604127) failed, [111](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51778807195) and [112](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51779001487) passed |
| 24 | K-19 | CI test reporting (K-19) | Anıl | `scripts/test_report_test_results.py` | `0064c85` | `65eef5f` | – | [Red](tdd/K-19-red.txt), [PipelineReport.md](PipelineReport.md) |

**Summary.** 24 cycles from all four members are merged on `main`: Erban 3, Anıl 9, Efe 9, Ayça 3. Cycles 4 to 23 have their failing and passing output in the repository or in CI, cycle 2 has its reports on #3, and cycle 24 has its Red output in the repository. For cycles 4 to 8 and 15 to 17 the output files are reruns of each commit on 24 December, as their records explain. The records also say which tests already passed in Red and why: they guard behavior that must not change.

## 2. Contribution by member

| Member | Requirements | Implementation | Automated tests and TDD | Reviews given |
|---|---|---|---|---|
| Erban | K-01 client and stakeholder analysis (#5), CR-03 follow-up decisions confirmed in the client role (#49), K-12 policy record (#34) | K-02 repository and CI (#1), K-04 (#4), K-06B (#7), K-08 packaging (#17), K-10 (#26), K-14 (#39), K-20 final readiness audit (#61) | Cycles 1 to 3 | #8, #15, #16, #28, #29, #36, #41, #57, #58, #59, #62, #65 |
| Anıl | K-07 change analysis (#35) | K-05 (#8), K-08B (#28), K-07 CR-01 and CR-04 (#40, #43), K-11 independent setup (#30), K-19 CI reporting (#58), K-23 fault injection (#62) | Cycles 4 to 8, 15 to 17 and 24, K-15 restart test (#37), TDD records (#60) | #1, #4, #5, #7, #17, #21, #26, #39, #42, #44 |
| Efe | K-03 SRS, models and architecture (#15, #36, #42, #44), K-13 validation (#29), K-21 final requirements, models and traceability (#65) | K-06A (#16), DEF-01 fix (#20), K-17 CR-02 (#57) | Cycles 9 to 14 and 19 to 21 | #27, #35, #38, #40, #43, #59, #61, #63 |
| Ayça | SR-03 rule clarification raised on [#33](https://github.com/Erbangurcan/OnlinePetAdoption/issues/33), adopted in #36. CR-03 analysis and follow-up decisions (#49, #63) | DEF-02 fix (#38), K-18 CR-03 (#63), K-12 Kanban metrics (#27), README WIP limits (#41), K-22 defect and process analysis (#59) | K-09 test (#21), cycle 18 (#38), cycles 22 and 23 with four verification tests (#63) | #20, #30, #34, #37, #60 |

Reviews are taken from the pull request timelines on GitHub.

## 3. AI assistance

Each member records their own use:

- Anıl: [ReliabilityResults.md](ReliabilityResults.md) section 7, [ChangeAnalysis.md](ChangeAnalysis.md) section 6, and "How the cycles were run" in [K-05.md](tdd/K-05.md), [K-07.md](tdd/K-07.md) and [K-08B.md](tdd/K-08B.md).
- Efe: PR #36.
- Ayça: below.

### 3.1 Ayça

Claude (Anthropic) helped with drafting, task prioritisation, and writing the tests, code and documents for K-09, K-12, K-16, K-18, K-22 and this record. Ayça decided what to test, asked the requirement owner and the client role about open rules before asserting them (SR-03 on #33, CR-03 on #49), ran every test on her own computer, pushed Red and Green separately so that CI recorded both, and made every review decision. Corrections came from team review: the K-12 analysis error (DEF-05), the defect counts in K-22 and the decision wording in K-18, all found by Efe. Ayça also had an unconfirmed date removed from the K-12 report.

## 4. Defense prompts

Each member should be able to answer these about their own work without notes.

**Erban**
1. In K-04, why does a rejected submission leave nothing in the store, and which test shows it?
2. What does the pipeline (K-02, K-08) check before it builds a release package, and what goes into the package?
3. How did the K-20 audit check that each requirement is verified, and which risk in its register matters most for the release?

**Anıl**
1. In K-05 cycle 4, two tests already passed in Red. Why are they still in the cycle?
2. Why do your K-05 commits lie seconds apart, and how can a reviewer check that each one holds the tested code?
3. What did K-19 change about how a failed CI run is reported, and how did you show the Red step?

**Efe**
1. Why did K-17 store closures in their own file instead of changing the application format?
2. How do closing an animal and approving an application avoid a race? Which test checks it?
3. What was DEF-01, and what does each of its two fix cycles test?

**Ayça**
1. Why is a cancelled placement a status change and not a separate record? What makes the animal available again?
2. Why did the data format go from 5 to 6, and what happens if you roll back to a format 5 release?
3. In K-18, why are the four Verify tests not counted as a TDD cycle?
4. In K-16, why did the length check move from `[StringLength]` into `OnPost`?
