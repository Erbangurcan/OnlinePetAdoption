# Kanban Flow Metrics and the Review Limit Change

Card: K-12 ([#24](https://github.com/Erbangurcan/OnlinePetAdoption/issues/24)). Owner: Ayça.
This report uses only existing board, issue, pull request and commit history. It adds no feature and changes no code.

## 1. Measurement rules

| Rule | Value |
|---|---|
| Observation window | 10 Dec 2026 00:00 to 20 Dec 2026, board snapshot read at 17:15 |
| Timezone | Europe/Istanbul (UTC+03:00). All times below are local. GitHub stores UTC; values were converted. |
| Unit of work | One board card (K-ID issue). DEF-01 ([PR #20](https://github.com/Erbangurcan/OnlinePetAdoption/pull/20)) has no card and is used only for Review WIP. |
| Cycle time | Kickoff definition: first entry into In Progress to Done, in elapsed hours (nights and weekends included). |
| WIP | Cards in In Progress and Review together. Review WIP is reported separately. |
| Throughput | Cards entering Done per calendar day. |
| Age | First entry into In Progress to the snapshot, for cards not yet Done. |
| Blocked work | Kickoff policy: a blocked card stays in its column, counts toward its limit and has its reason, owner and timestamp recorded. |

### 1.1 Missing data and the proxies used

GitHub Projects does not keep a history of status moves for this board. No issue timeline, project view, Insights chart or API response shows when a card entered Ready, In Progress, Review or Done. Column limit changes are not logged either. No dates were invented. Each boundary uses the earliest public timestamp that stands for it:

| Boundary | Proxy | Source |
|---|---|---|
| Entry into In Progress | First commit on the card's pull request branch (author date) | PR timeline, `committed` |
| Entry into Review | Pull request opened, or marked ready for review when it was a draft | PR timeline |
| First review decision | First approving review | PR timeline, `reviewed` |
| Done | Issue closed. For K-01 and K-06B, the PR merge (see note 2). | Issue `closed_at`, PR `merged_at` |

Limits of these proxies:

1. Commit author dates come from each developer's machine clock, and work done before the first commit is not counted. Cycle times are therefore lower bounds.
2. K-01 ([#13](https://github.com/Erbangurcan/OnlinePetAdoption/issues/13)) and K-06B ([#14](https://github.com/Erbangurcan/OnlinePetAdoption/issues/14)) were created and closed within seconds on 18 Dec 00:03–00:04, after their PRs had merged. Their board history is a record-keeping step, so their merge time is used as Done.
3. A PR being open does not prove the card was in the Review column. Cards may have stayed in In Progress until a Review slot was free.
4. No blocked records exist. K-03 has been waiting for the client interview and independent review (#13) since 18 Dec 16:26 ([comment on #10](https://github.com/Erbangurcan/OnlinePetAdoption/issues/10#issuecomment-7841723900)), but it was not marked blocked.
5. The time of the Review limit change from 1 to 2, and of the In Progress change from 2 to 4, is unknown (section 4).

## 2. Source cards and timestamps

| Card | PR | In Progress (first commit) | Review (PR open) | First approval | Merged | Done | Cycle time (h) |
|---|---|---|---|---|---|---|---|
| K-02 [#2](https://github.com/Erbangurcan/OnlinePetAdoption/issues/2) | [#1](https://github.com/Erbangurcan/OnlinePetAdoption/pull/1) | 10 Dec 17:12 | 10 Dec 17:13 | 10 Dec 18:17 | 10 Dec 23:12 | 11 Dec 01:23 | 8.2 |
| K-04 [#3](https://github.com/Erbangurcan/OnlinePetAdoption/issues/3) | [#4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4) | 11 Dec 01:52 | 17 Dec 02:09 | 17 Dec 02:13 | 17 Dec 02:19 | 17 Dec 02:21 | 144.5 |
| K-01 [#13](https://github.com/Erbangurcan/OnlinePetAdoption/issues/13) | [#5](https://github.com/Erbangurcan/OnlinePetAdoption/pull/5) | 17 Dec 15:37 | 17 Dec 15:39 | 17 Dec 17:00 | 17 Dec 17:10 | 17 Dec 17:10 (merge) | 1.5 |
| K-06B [#14](https://github.com/Erbangurcan/OnlinePetAdoption/issues/14) | [#7](https://github.com/Erbangurcan/OnlinePetAdoption/pull/7) | 17 Dec 17:18 | 17 Dec 17:25 | 17 Dec 17:42 | 17 Dec 17:43 | 17 Dec 17:43 (merge) | 0.4 |
| K-05 [#6](https://github.com/Erbangurcan/OnlinePetAdoption/issues/6) | [#8](https://github.com/Erbangurcan/OnlinePetAdoption/pull/8) | 17 Dec 17:36 | 17 Dec 17:50 | 17 Dec 18:13 | 17 Dec 18:37 | 17 Dec 18:37 | 1.0 |
| K-03 [#10](https://github.com/Erbangurcan/OnlinePetAdoption/issues/10) | [#15](https://github.com/Erbangurcan/OnlinePetAdoption/pull/15) | 18 Dec 00:14 | 18 Dec 16:24 (draft opened 00:15) | 18 Dec 01:30 (on the draft) | 18 Dec 16:24 | Not done | Age 65.0 |
| K-06A [#11](https://github.com/Erbangurcan/OnlinePetAdoption/issues/11) | [#16](https://github.com/Erbangurcan/OnlinePetAdoption/pull/16) | 18 Dec 01:03 | 18 Dec 01:08 | 18 Dec 01:28 | 18 Dec 16:18 | 18 Dec 16:25 | 15.4 |
| K-08 [#9](https://github.com/Erbangurcan/OnlinePetAdoption/issues/9) | [#17](https://github.com/Erbangurcan/OnlinePetAdoption/pull/17) | 18 Dec 01:46 | 18 Dec 01:48 | 18 Dec 13:36 | 18 Dec 14:42 | 18 Dec 14:42 | 12.9 |
| K-09 [#18](https://github.com/Erbangurcan/OnlinePetAdoption/issues/18) | [#21](https://github.com/Erbangurcan/OnlinePetAdoption/pull/21) | 18 Dec 22:50 | 18 Dec 23:56 | 19 Dec 14:15 | 20 Dec 16:42 | 20 Dec 16:42 | 41.9 |
| K-10 [#22](https://github.com/Erbangurcan/OnlinePetAdoption/issues/22) | [#26](https://github.com/Erbangurcan/OnlinePetAdoption/pull/26) | 20 Dec 16:54 | 20 Dec 17:07 | 20 Dec 17:12 | Open | Not done | Age 0.3 |
| DEF-01 (no card) | [#20](https://github.com/Erbangurcan/OnlinePetAdoption/pull/20) | 18 Dec 23:31 | 18 Dec 23:40 | 19 Dec 00:10 | 19 Dec 00:14 | – | – |

Cards not started at the snapshot (no In Progress entry, so no cycle time or age): K-07 [#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12) (Backlog, created 18 Dec 00:01), K-08B [#19](https://github.com/Erbangurcan/OnlinePetAdoption/issues/19) (Ready, created 18 Dec 14:37), K-11 [#23](https://github.com/Erbangurcan/OnlinePetAdoption/issues/23), K-12 [#24](https://github.com/Erbangurcan/OnlinePetAdoption/issues/24) and K-13 [#25](https://github.com/Erbangurcan/OnlinePetAdoption/issues/25) (Backlog, created 20 Dec 16:48).

## 3. Metrics

### 3.1 WIP

Board at the snapshot: Backlog 4, Ready 1, In Progress 1 of 4 (K-03), Review 1 of 2 (K-10), Done 8.

From the proxies above:

- Highest total WIP: **3**, from 18 Dec 01:46 to 14:42 (K-03, K-06A, K-08). This equals the original combined limit of 3 (In Progress 2 + Review 1).
- Review WIP (PRs open and not in draft): highest **2**, from 18 Dec 01:48 to 14:42 (K-06A, K-08), and again from 18 Dec 23:56 to 19 Dec 00:14 (K-09, DEF-01). The K-03 PR was a draft until 18 Dec 16:24, so it is not counted before then. Under a Review limit of 1, either these were limit breaches or the cards waited in In Progress with their PRs already open. The board history cannot tell which.

### 3.2 Throughput

| Day (local) | Cards entering Done | Cards |
|---|---|---|
| 11 Dec | 1 | K-02 |
| 17 Dec | 4 | K-04, K-01, K-06B, K-05 |
| 18 Dec | 2 | K-06A, K-08 |
| 19 Dec | 0 | – |
| 20 Dec | 1 | K-09 |

Total 8, matching the Done column. That is 0.7 cards per day over the 11-day window, or 3 per day over the two-day delivery window (17–18 Dec). Using issue close times instead of merges for K-01 and K-06B moves those two cards to 18 Dec without changing the total.

### 3.3 Cycle time

Completed cards (n = 8): 0.4, 1.0, 1.5, 8.2, 12.9, 15.4, 41.9 and 144.5 hours. **Median 10.6 h.** Excluding K-04, which includes six idle days before the delivery window (no commits between 11 Dec 02:14 and 17 Dec 01:26), the median is **8.2 h**.

Where the time went:

| Card | Cycle time (h) | Time in Review (PR open → merge, h) | Waiting for first approval (h) | Approval → merge (h) |
|---|---|---|---|---|
| K-01, K-06B, K-05 | 0.4–1.5 | 0.3–1.5 | 0.3–1.3 | 0.0–0.4 |
| K-02 | 8.2 | 6.0 | 1.1 | 4.9 |
| K-08 | 12.9 | 12.9 | 11.8 | 1.1 |
| K-06A | 15.4 | 15.2 | 0.3 | 14.8 |
| K-03 (PR only) | – | 0.0 | Approved on the draft (01:30) | – |
| K-09 | 41.9 | 40.8 | 14.3 | 26.4 |

The K-03 PR was a draft from 18 Dec 00:15 to 16:24 while the scenario and test links requested in #10 were added. That time counts as In Progress, not Review, and the PR merged the minute it was marked ready.

Apart from K-04, every card that took more than 8 hours had its PR open for most of its cycle time. The time from first commit to PR was at most about an hour.

### 3.4 Age of unfinished work

| Card | Column at snapshot | Age (h) | Note |
|---|---|---|---|
| K-03 | In Progress | 65.0 | PR merged 18 Dec 16:24. The card stays open while it waits for the client interview and independent review (#13). This is waiting, not active work, and it is not marked blocked. |
| K-10 | Review | 0.3 | Approved 20 Dec 17:12, not merged at the snapshot. |

## 4. Review bottleneck and the limit change from 1 to 2

### 4.1 Observed bottleneck

On the night of 17–18 Dec, two PRs entered Review 40 minutes apart: K-06A (01:08) and K-08 (01:48). With a Review limit of 1, only one of them had a slot. A limit of 2 would have fitted both. K-06A was approved at 01:28, but nothing merged until 14:42. Both PRs left Review between 14:42 and 16:18 on 18 Dec. The K-03 PR was opened as a draft at 00:15 and did not enter Review until 16:24.

Two kinds of waiting made up the queue. K-06A waited 14.8 h between approval and merge, keeping its Review slot after the review was done. K-08 waited 11.8 h overnight for its first review. K-03 kept a WIP slot after merging because it was waiting for client input.

### 4.2 The limit change

| | Kickoff and README | Board at the snapshot |
|---|---|---|
| In Progress limit | 2 | 4 |
| Review limit | 1 | 2 |

**Reason for In Progress 4:** Anıl explained in the team chat on 20 Dec 17:26 that the team has four members and each should be able to work at the same time. With this setting the In Progress limit equals the team size.

**Review 1 → 2:** Erban raised the Review limit so that work would not get stuck in Review. Source: team chat, 20 Dec 17:31–17:38.

**Not recorded:** the time of either change, and who changed In Progress. The README still lists In Progress 2 and Review 1.

### 4.3 Before and after

The change time is unknown, so this comparison splits the data at the end of the bottleneck episode (18 Dec 16:25). It does not split at the change itself.

| | Before (PRs opened 17–18 Dec night) | After (PRs opened from 18 Dec evening) |
|---|---|---|
| PRs | K-06A, K-08 | K-09, DEF-01, K-10 |
| Highest Review WIP | 2 | 2 |
| Waiting for first approval (h) | 0.3, 11.8 | 14.3, 0.5, 0.1 |
| Approval → merge (h) | 14.8, 1.1 | 26.4, 0.1, open |
| PR open → merge (h) | 15.2, 12.9 | 40.8, 0.6, open |

K-03 is left out because its PR was a draft for the whole episode and merged as soon as it was marked ready.

What can be said:

- After the episode, Review WIP never exceeded 2. A limit of 2 would have covered every later overlap, such as K-09 and DEF-01 on 18 Dec 23:56–00:14.
- Review WIP peaked at 2 both before and after the split. The night episode fits the new limit of 2 but breaks the old limit of 1.
- The wait after approval did not get shorter. K-09 waited longest of all (26.4 h). Its approval came on Saturday 19 Dec and it merged on Sunday 20 Dec, so the weekend also played a part.
- A higher Review limit lets more PRs wait at once. It does not make approved PRs merge sooner.
- With two PRs before the split and three after it, one of them still open, these figures show what happened. They are not enough to say whether the change helped.

## 5. Limitations

- The column history of GitHub Projects is not available, so every stage boundary is a proxy (section 1.1).
- The limit change times are unknown, so before and after are split by an observed event instead.
- The samples are small: 8 completed cards, 2 PRs before the split and 3 after it.
- Elapsed hours include nights and a weekend. A team that works only in the evenings will see long elapsed review times even when reviews are prompt during working hours.
- Two cards (K-01, K-06B) were created after their work was merged, so their board timing is reconstructed.

## 6. Suggested next check

For the next five cards that reach Review, record on the card when it enters Review, is approved and is merged. A project date field or a short comment at each move is enough. Then check whether approval → merge stays under 2 hours with a Review limit of 2. If it does not, add the policy "the author merges within one working session after approval, or the card returns a slot". Also update the README to the current limits (In Progress 4, Review 2), and record the time of any future limit change on the board or in this file.
