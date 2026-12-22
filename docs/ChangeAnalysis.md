# K-07 | Change analysis

- Card: K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)). Owner: Anıl Güler.
- Baseline: [Requirements.md](Requirements.md) version 0.4 and the code on `main` at `2ac1e38`.
- Change requests: CR-01 and CR-02 from the K-13 preparation in
  [draft PR #29](https://github.com/Erbangurcan/OnlinePetAdoption/pull/29) (`docs/ValidationEvidence.md`, revision `f114ca1`).
- Status: **Blocked. Both changes wait for a client decision.** No requirement,
  test or code is changed until a decision is recorded.

## 1. Blocker

The K-07 card asks for a regression test and an implementation only after a
change is agreed. On 22 December 2026:

- The simulated client session and the independent review in K-13
  ([#25](https://github.com/Erbangurcan/OnlinePetAdoption/issues/25)) have not
  taken place. Its session log says "No feedback recorded".
- No confirmed decision has been sent to #12.

As the card allows, this document submits only the change analysis. The team
does not decide the changes itself, and AI-drafted text does not count as client
feedback.

Unblocks when: a dated client decision for CR-01 or CR-02 is recorded in K-13
and sent to #12 with the affected rule and acceptance criterion.

## 2. Change requests

### CR-01 Duplicate applications

| Item | Record |
|---|---|
| Source | Open question Q9 in Requirements.md section 13. Raised as CR-01 in K-13 preparation by Efe, 20 December 2026 |
| Date recorded here | 22 December 2026 |
| Current rule | The same applicant may submit any number of applications for the same animal. Each one becomes a separate Submitted case (SR-04, FS-01, decision table row 5). |
| Proposed rule | Refuse a new application when the same applicant already has a Submitted application for the same animal. Store nothing. Applications that are Approved, Rejected or Closed do not block a new one. |
| Reason | Duplicates add noise to the staff queue, and approving one closes the applicant's other cases as competitors. |
| Decision | **Pending client decision** (Q9) |

Questions the client must answer before implementation:

1. Is a duplicate refused, or is the applicant sent to their existing receipt?
2. May an applicant apply again after a rejection?
3. Are applicant IDs compared exactly, or ignoring letter case? The current code
   trims spaces only.

Impact if agreed:

| Area | Change |
|---|---|
| Requirements | SR-04 gains the duplicate rule. FS-01 Requires and Errors gain a duplicate case. New decision table row before row 5. New business rule BR-05. Q9 closed. |
| Acceptance tests | New T7: submit the same applicant twice for the same available animal. The second attempt is refused, the store still has one case, also after a restart. |
| Code | `AdoptionApplicationService.Submit`: check inside the existing lock, with the placement check, so two parallel duplicates cannot both pass. `Apply.cshtml.cs`: show the refusal, as for the 409 result today. |
| Existing tests | Two web tests in `AdoptionWebFlowTests.cs` submit twice for Milo with the same applicant ID, because the `SubmitAsync` helper always sends `applicant-web-test`: `Receipt_ForApplicationClosedByPlacement_ShowsReasonAsClosed` and `StaffPage_ForApplicationClosedByPlacement_ShowsReasonAsClosed`. With CR-01 the second submission is refused, so both tests fail. The competing application must use a different applicant ID. The DEF-01 behavior they check stays the same. `Catalog_AfterPlacement_ShowsAdoptedAndRefusesNewApplicationsAfterRestart` also submits twice with that ID, but the first application is already Approved, so it is still refused for the placement (409) and needs no change. Service tests and `ApplicationHistoryIsolationTests.cs` already use a different applicant ID for each application. |
| Data | No format change. Duplicates stored before the change stay unchanged. |
| Regression risk | Low to medium. Different applicants for the same animal must still be accepted, which K-06A placement tests rely on. The two web tests above must be updated in the same change, before the rule is implemented, so the suite stays green. |

### CR-02 Closing an animal to new applications

| Item | Record |
|---|---|
| Source | Open question Q8 in Requirements.md section 13. Raised as CR-02 in K-13 preparation by Efe, 20 December 2026 |
| Date recorded here | 22 December 2026 |
| Current rule | Availability is fixed in `ShelterCatalog`. Staff cannot make an animal unavailable. Suspension is not supported and the transition is refused (state model, Q8). |
| Proposed rule | Authorized staff may mark an available animal as unavailable, for example for medical care, with a reason. Its Submitted applications are closed with that reason. New applications are refused while it is unavailable. |
| Reason | Staff cannot stop new applications without making a placement. |
| Decision | **Pending client decision** (Q8) |

Questions the client must answer before implementation:

1. Who may mark an animal unavailable and make it available again?
2. Are open applications closed, or kept and paused until the animal returns?
3. What reason does the applicant see on the receipt?

Impact if agreed:

| Area | Change |
|---|---|
| Requirements | SR-01 and BR-01 refer to a stored availability. SR-11 gains a second closing reason. State model gains Available → Unavailable and, if agreed, Unavailable → Available. New system requirement for the staff action, linked to SR-06 and SR-07. New form specification FS-03. Q8 closed. |
| Acceptance tests | New T8: staff mark an animal with two Submitted cases unavailable. Both close with the reason, the catalog shows Unavailable, a new application is refused, also after a restart. Without staff authority, nothing changes. |
| Code | Availability must be stored instead of read from the fixed catalog. New staff action and page. Close competing cases with the same locking as approval. |
| Data | New stored availability records. The data format version (K-08B) must increase, so rollback to older packages is refused as designed. A new closing reason is a new text, not a new status. |
| Regression risk | Medium to high. It touches the catalog, submission, placement and rollback. It needs about one full day and should be a card of its own. |

## 3. Proposed order

If both are agreed, implement CR-01 first: it is small and changes no data
format. Plan CR-02 as a separate card after its questions are answered.

For each agreed change, follow the card:

1. Link the affected requirement and acceptance criterion.
2. For CR-01, first give the competing applications in the two web tests listed
   above their own applicant ID, and run the suite (still green).
3. Commit a failing regression test (Red).
4. Implement the revised rule (Green).
5. Run the full test suite and CI.
6. Update Requirements.md with a new version in its change history.

## 4. Review

- Reviewer: Efe (K-07 card), as owner of K-13 and K-03.
- Please check that the current rules and the affected requirements are stated
  correctly, and that no decision is presented as agreed.

## 5. AI assistance

Claude (Anthropic) compared CR-01 and CR-02 with the requirements and code and
drafted this analysis. Anıl reviewed it. The analysis contains no client
feedback.
