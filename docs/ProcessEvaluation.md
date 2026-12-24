# Defect Analysis and Kanban Process Evaluation

Card: K-22 ([#48](https://github.com/Erbangurcan/OnlinePetAdoption/issues/48)). Owner: Ayça.
This report updates the K-12 measurements ([KanbanMetrics.md](KanbanMetrics.md)) to 24 December, analyses the defects in [DefectLog.md](DefectLog.md) and evaluates two process changes.

## 1. Measurement rules

| Rule | Value |
|---|---|
| Observation window | 10 Dec 2026 to 24 Dec 2026. Board snapshot read on 24 Dec at 15:40. |
| Timezone | Europe/Istanbul (UTC+03:00). All times are local. |
| Stage boundaries | Same proxies as K-12, section 1.1: first commit = In Progress, PR opened or marked ready = Review, first approval after that, merge, issue closed = Done. GitHub Projects keeps no column history. |
| Cycle time, WIP, throughput, age | Same definitions as K-12, section 1, in elapsed hours |
| Data | Issue and PR timelines from the GitHub API. Figures computed with a script, not by hand (lesson from DEF-05). |

Additional limitations since K-12:

- Several commits were prepared earlier and applied later with `git am`. Their author date is when the change was written, not when it was pushed. This affects K-12, K-16 and the README PR (#41).
- K-07 was closed on 22 Dec and reopened. Its Done time is the final close on 23 Dec.
- K-12 was closed on 22 Dec at 23:30, eight minutes before its PR merged. The close time is used.

## 2. Defect analysis

### 2.1 Defects

| ID | Symptom | Found by | Requirement | Root cause | Severity | Fix | Regression evidence |
|---|---|---|---|---|---|---|---|
| [DEF-01](DefectLog.md) | Closed application shown without reason, in the available style | Ayça, manual walkthrough before writing K-09 tests | SR-11 | Views not updated for a new status; tested only at service level | Medium | PR #20 | 2 Red/Green cycles, runs 24 to 27 |
| [DEF-02](DefectLog.md) | 64-character ID with surrounding spaces refused; `maxlength` counted spaces | Ayça, code reading while writing K-16 boundary tests | SR-03 | Validation and storage used different values | Low | PR #38 | Red run 55 failed, Green run 56 and Refactor run 57 passed |
| [DEF-03](DefectLog.md) | Pipeline on `main` failed with MSB1009 | First CI run on `main` | Done needs CI (K-02) | Workflow and test project changed in different places | High (pipeline) | PR #1 | Run 5 and all later runs |
| [DEF-04](DefectLog.md) | README said placement was not implemented and gave a wrong data path | Anıl, independent setup (K-11) | Done: documentation current | Behavior changed without a documentation update; not checked in review | Low to medium | PRs #30, #41 | Setup repeated from the corrected README |
| [DEF-05](DefectLog.md) | K-12 report counted a draft PR as Review and drew a wrong conclusion | Efe, peer review of PR #27 | K-12 metrics | Stated rule not applied to one PR; figures derived by hand | Medium (document) | Commit `02cc889` | Efe's approval; figures now script-derived |

All five are real defects from this project. None is a controlled exercise.

### 2.2 What the defects show

| Question | Answer |
|---|---|
| Where were they found? | Before merge: DEF-05 (review). After merge: DEF-01, DEF-02, DEF-03, DEF-04. DEF-02 had been on `main` since PR #4 (17 Dec) when the K-16 boundary tests found it on 22 Dec. |
| Who found the escaped ones? | Not the PR reviewer. DEF-01 was found by the next card's walkthrough, DEF-02 by later boundary tests, DEF-03 by CI and DEF-04 by an independent setup. |
| Common cause | Four of five come from something that changed in one place and not in another: views and status (DEF-01), validation and storage (DEF-02), workflow and project (DEF-03), behavior and README (DEF-04). DEF-05 is a rule that was stated but not applied everywhere. |
| What reviews checked | The diff. None of the escaped defects was visible in the diff alone: each needed a question about something outside it. |

This pattern is the reason for the second process change (section 5).

## 3. Flow metrics

### 3.1 Cards and timestamps

| Card | Issue | PRs | In Progress | Review | First approval | Merged | Done | Cycle time (h) |
|---|---|---|---|---|---|---|---|---|
| K-02 | #2 | 1 | 10 Dec 17:12 | 10 Dec 17:13 | 10 Dec 18:17 | 10 Dec 23:12 | 11 Dec 01:23 | 8.2 |
| K-04 | #3 | 4 | 11 Dec 01:52 | 17 Dec 02:09 | 17 Dec 02:13 | 17 Dec 02:19 | 17 Dec 02:21 | 144.5 |
| K-01 | #13 | 5 | 17 Dec 15:37 | 17 Dec 15:39 | 17 Dec 17:00 | 17 Dec 17:10 | 17 Dec 17:10 | 1.5 |
| K-06B | #14 | 7 | 17 Dec 17:18 | 17 Dec 17:25 | 17 Dec 17:42 | 17 Dec 17:43 | 17 Dec 17:43 | 0.4 |
| K-05 | #6 | 8 | 17 Dec 17:36 | 17 Dec 17:50 | 17 Dec 18:13 | 17 Dec 18:37 | 17 Dec 18:37 | 1.0 |
| K-08 | #9 | 17 | 18 Dec 01:46 | 18 Dec 01:48 | 18 Dec 13:36 | 18 Dec 14:42 | 18 Dec 14:42 | 12.9 |
| K-06A | #11 | 16 | 18 Dec 01:03 | 18 Dec 01:08 | 18 Dec 01:28 | 18 Dec 16:18 | 18 Dec 16:25 | 15.4 |
| K-09 | #18 | 21 | 18 Dec 22:50 | 18 Dec 23:56 | 19 Dec 14:15 | 20 Dec 16:42 | 20 Dec 16:42 | 41.9 |
| K-10 | #22 | 26 | 20 Dec 16:54 | 20 Dec 17:07 | 20 Dec 17:12 | 20 Dec 17:32 | 20 Dec 17:32 | 0.6 |
| K-08B | #19 | 28 | 20 Dec 17:47 | 20 Dec 17:49 | 20 Dec 19:16 | 20 Dec 19:18 | 20 Dec 19:18 | 1.5 |
| K-11 | #23 | 30 | 20 Dec 19:28 | 20 Dec 19:32 | 20 Dec 19:54 | 20 Dec 20:51 | 20 Dec 20:51 | 1.4 |
| K-12 | #24 | 27, 34 | 20 Dec 17:21 | 20 Dec 17:48 | 22 Dec 22:20 | 22 Dec 23:38 | 22 Dec 23:30 | 54.1 |
| K-16 | #33 | 38 | 22 Dec 22:23 | 23 Dec 00:08 | 23 Dec 00:11 | 23 Dec 00:16 | 23 Dec 00:16 | 1.9 |
| K-15 | #32 | 37 | 22 Dec 22:39 | 22 Dec 23:14 | 23 Dec 00:12 | 23 Dec 00:21 | 23 Dec 00:21 | 1.7 |
| K-13 | #25 | 29 | 20 Dec 18:31 | 23 Dec 00:34 | 23 Dec 00:54 | 23 Dec 00:55 | 23 Dec 00:57 | 54.4 |
| K-03 | #10 | 15, 36, 42, 44 | 18 Dec 00:14 | 23 Dec 00:44 | 23 Dec 00:52 | 23 Dec 00:57 | 23 Dec 00:59 | 120.7 |
| K-07 | #12 | 35, 40, 43 | 22 Dec 21:46 | 22 Dec 21:49 | 22 Dec 22:23 | 23 Dec 21:05 | 23 Dec 22:39 | 24.9 |
| K-14 | #31 | 39 | 22 Dec 23:45 | 22 Dec 23:49 | 23 Dec 22:53 | 23 Dec 22:55 | 23 Dec 22:55 | 23.2 |
| K-17 | #45 | 57 | 24 Dec 01:42 | 24 Dec 01:53 | – | – | Not done | Age 14.0 |
| K-19 | #46 | 58 | 24 Dec 14:36 | 24 Dec 14:37 | – | – | Not done | Age 1.1 |

K-03's PRs #42 and #44 merged on 23 Dec, after its issue was closed; they are requirement updates for K-07 and are not counted in its cycle time.

### 3.2 WIP

- Board at the snapshot: Backlog 7, Ready 3, In Progress 0 of 4, Review 2 of 2 (K-17, K-19), Done 18.
- Highest total WIP from the proxies: **6**, on 22 Dec from 22:39 to 23:30 (K-03, K-07, K-12, K-13, K-15, K-16), and again from 23:45 to 00:16 with K-14 in place of K-12. That equals the combined limit of 6 (4 + 2). Two of those cards, K-03 and K-13, were waiting for the client session, not being worked on.
- Highest number of open, non-draft PRs: **4**, on 23 Dec from 00:44 to 00:55 (K-03, K-07, K-13, K-14). A card can keep an open PR while it waits in In Progress, so this count is an upper bound for the Review column. The board history cannot show where these four cards were. On the board at 22 Dec 22:38, Review showed 2 of 2.

### 3.3 Throughput

| Day (local) | Cards entering Done |
|---|---|
| 11 Dec | 1 (K-02) |
| 17 Dec | 4 (K-04, K-01, K-06B, K-05) |
| 18 Dec | 2 (K-08, K-06A) |
| 20 Dec | 4 (K-09, K-10, K-08B, K-11) |
| 22 Dec | 1 (K-12) |
| 23 Dec | 6 (K-16, K-15, K-13, K-03, K-07, K-14) |

18 cards in 15 calendar days, 1.2 per day. On the six days with completions, 3 per day. The Done column shows 18, which matches.

### 3.4 Cycle time

Completed cards (n = 18): **median 10.6 h**, 85th percentile 54.1 h. Without K-04, which includes six idle days, the median is **8.2 h**.

Eight of the 18 cards took under 2 hours. Every card above 20 hours spent most of that time waiting, not working:

| Card | Cycle time (h) | Main wait |
|---|---|---|
| K-04 | 144.5 | Six days with no commits before the delivery window |
| K-03 | 120.7 | Waiting for the client session and independent review (K-13) |
| K-13 | 54.4 | Draft until the client session entries were recorded |
| K-12 | 54.1 | Rework after changes requested (20 Dec 18:30), resubmitted on 22 Dec |
| K-09 | 41.9 | Approved on Saturday 19 Dec, merged on Sunday 20 Dec |
| K-07 | 24.9 | Waiting for the client decisions on CR-01 and CR-04 |
| K-14 | 23.2 | First review the next afternoon, then rework after changes requested |

### 3.5 Age of unfinished work

| Card | Column | Age (h) | Note |
|---|---|---|---|
| K-17 | Review | 14.0 | Ready for review since 24 Dec 01:53, no review yet |
| K-19 | Review | 1.1 | PR opened 24 Dec 14:37 |

The other eight open cards have not started (no commits), so they have no age.

## 4. Process change 1: WIP limits raised

**Decision.** Review was raised from 1 to 2 by Erban so that work would not get stuck in Review, and In Progress from 2 to 4 so that each of the four members can work at the same time (team chat, 20 Dec). Recorded in the kickoff policy in [PR #34](https://github.com/Erbangurcan/OnlinePetAdoption/pull/34). The time of the change was not recorded.

**Before and after.** The split is the end of the 17–18 Dec night episode (18 Dec 16:25), as in K-12, section 4.3.

| | Before (8 PRs) | After (20 PRs) |
|---|---|---|
| Highest open, non-draft PRs | 2 | 4 |
| Waiting for first approval, median (h) | 0.37 | 0.41 |
| Approval → merge, median (h) | 0.28 | 0.12 |
| Approval → merge over 4 h | 2 (K-06A 14.8, K-02 4.9) | 2 (K-09 26.4, K-07 #40 13.0) |
| PR open → merge, median (h) | 1.15 | 0.91 |
| Changes requested | 0 | 3 (#27, #35, #39) |

**Assessment.**

- Typical review flow was already fast and stayed fast. The median wait after approval fell from 17 to 7 minutes.
- The long waits did not go away. Both long waits after approval in the second period happened overnight or at the weekend, as before. A higher limit does not make an approved PR merge sooner (K-12 finding, confirmed).
- The higher limit did not stop the queue from growing. On the night of 22 Dec, four non-draft PRs were open together, twice the Review limit.
- Reviews became stricter. Changes were requested three times after the split and never before it. One of those reviews caught DEF-05 before it merged.
- With 8 and 20 PRs, these figures describe what happened. They do not show that the limit change caused the differences.

## 5. Process change 2: a shared review checklist

**Before.** DEF-01 proposed a review checklist on 18 Dec, but it was never adopted as a team policy. In 15 sampled PRs, a "Review Checklist" section appears in 6 (#16, #20, #29 by Efe; #35, #37, #40 by Anıl) and is missing in 9 (#4, #17, #34, #39 by Erban; #8 by Anıl; #21, #27, #38, #41 by Ayça). The sections that were read list questions for that PR only. Four of the five defects reached `main` without being caught in review (section 2.2), each because a question outside the diff was not asked.

**Change.** This PR adds [.github/pull_request_template.md](../.github/pull_request_template.md). Every new PR starts with five checks, one per defect, and a line for the reviewer to confirm they checked them.

**After.** No data yet: the template applies only to PRs opened after it is merged. At the final checkpoint (K-24 and K-28), measure for the PRs opened after the merge:

| Measure | Before (baseline) |
|---|---|
| PRs with the checklist completed | 6 of 15 sampled (40%), none shared |
| Defects found before merge (review or tests) | 1 of 5 |
| Defects found after merge | 4 of 5 |
| Changes requested | 3 of 28 PRs |

The change helps if more defects are found before merge than after. Fewer escaped defects alone would not be enough, because fewer PRs remain.

## 6. Limitations

- All stage boundaries are proxies. The board keeps no history of moves, and the time of the limit change is unknown.
- The before/after samples are small and fall on different days of the project, with different kinds of work.
- PR checklist usage was sampled, not counted for every PR.
- The second change has no after-data yet.

## 7. Next check

At the final checkpoint, add the PRs opened after this one to section 3 and fill in the "after" column of section 5. If the Review column fills again, record which cards wait in In Progress with an open PR and for how long.
