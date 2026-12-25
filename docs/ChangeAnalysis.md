# K-07 | Change analysis

- Card: K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)). Owner: Anıl Güler.
- Baseline: [Requirements.md](Requirements.md) version 0.4 and the code on `main` at `b320b98`.
  The CR-04 part uses `main` at `0fa0ca5`.
- Change requests: CR-01 to CR-04 from K-13
  ([PR #29](https://github.com/Erbangurcan/OnlinePetAdoption/pull/29), [ValidationEvidence.md](ValidationEvidence.md)).
- Status: **CR-01 and CR-04 agreed and implemented in this card. CR-02 (agreed
  with a change) is implemented in K-17. CR-03 (agreed) is implemented in K-18.**

## 1. Decisions

The first version of this analysis (PR #35) was written while the decisions were
pending. CR-01 and CR-02 were recorded on 22 December 2026, CR-03 and CR-04 on
23 December 2026:

- Simulated client session: K-13 session log, PR #29 revision `54a0512`,
  section 4. The client role was played by Erban Gürcan, a team member, with AI
  assistance. It is not outside feedback and not the independent review.
- Sent to K-07 by Efe on #12 on 22 December 2026, with the affected rules and
  the acceptance criterion for CR-01.
- CR-03 and CR-04 come from the independent review (IR-04 and IR-02). The same
  client role answered them on PR #29 (revision `b717285`, section 4), and Efe
  sent them to #12.

| ID | Recorded decision | Points the client did not decide |
|---|---|---|
| CR-01 | The same applicant cannot have more than one active application for the same animal. | Applying again after a rejection. The team assumption in 2.1 stays in use. Letter case was decided later in CR-04. |
| CR-02 | Authorized staff can temporarily close an animal to applications. Existing applications are kept, but cannot be approved until the animal is reopened. | The text an applicant sees while the animal is closed. |
| CR-03 | If the approved applicant does not come or withdraws, authorized staff can make the animal available again. Previously closed applications stay closed. | Listed in the CR-03 part below. |
| CR-04 | Applicant IDs are not case-sensitive. A101 and a101 are the same applicant. | None. |

## 2. Change requests

### CR-01 Duplicate applications

| Item | Record |
|---|---|
| Source | Open question Q9 in Requirements.md section 13. Raised as CR-01 in K-13 preparation by Efe, 20 December 2026 |
| Date recorded here | 22 December 2026, updated 23 December 2026 |
| Old rule | The same applicant may submit any number of applications for the same animal. Each one becomes a separate Submitted case (SR-04, FS-01, decision table row 5). |
| Revised rule | Refuse a new application when the same applicant already has a Submitted application for the same animal. Store nothing. A Rejected application does not block a new one. |
| Reason | Duplicates add noise to the staff queue, and approving one closes the applicant's other cases as competitors. |
| Decision | **Agreed on 22 December 2026** (Q9). Implemented in this card. |
| Affected rules | SR-04, FS-01, decision table row 5 |

#### 2.1 Acceptance criterion and team assumptions

Acceptance criterion T7, as sent to #12: given a Submitted application, when the
same applicant applies again for the same animal, then the request is refused,
nothing new is stored, and this still holds after a restart.

The client did not decide these points, so the team assumptions apply and are
tested:

| Point | Team assumption | Why |
|---|---|---|
| Applying again after a rejection | Allowed | A rejected application is not active. An earlier draft answer proposed a 30-day wait, but the final decisions do not include it. |
| Letter case | Replaced by the client decision in CR-04. CR-01 first compared IDs exactly. | See CR-04 below. |
| Refuse or redirect | Refuse with 409 and a message on the form | The criterion says the request is refused. The message keeps the applicant from retrying blindly. |

Approved and Closed applications need no extra rule: both exist only after a
placement, and a placed animal already refuses every new application.

Impact:

| Area | Change |
|---|---|
| Requirements | SR-04 gains the duplicate rule. FS-01 Requires and Errors gain a duplicate case. New decision table row before row 5. New business rule BR-05. Q9 closed. The text is proposed in section 4, for Efe to add in K-03. |
| Acceptance tests | New T7, as in 2.1. |
| Code | `AdoptionApplicationService.Submit`: check inside the existing lock, with the placement check, so two parallel duplicates cannot both pass. `Apply.cshtml.cs`: return 409 and show why the application was refused. |
| Existing tests | Two web tests in `AdoptionWebFlowTests.cs` submit twice for Milo with the same applicant ID, because the `SubmitAsync` helper always sends `applicant-web-test`: `Receipt_ForApplicationClosedByPlacement_ShowsReasonAsClosed` and `StaffPage_ForApplicationClosedByPlacement_ShowsReasonAsClosed`. With CR-01 the second submission is refused, so both tests fail. The competing application must use a different applicant ID. The DEF-01 behavior they check stays the same. `Catalog_AfterPlacement_ShowsAdoptedAndRefusesNewApplicationsAfterRestart` also submits twice with that ID, but the first application is already Approved, so it is still refused for the placement (409) and needs no change. Service tests and `ApplicationHistoryIsolationTests.cs` already use a different applicant ID for each application. |
| Data | No format change. Duplicates stored before the change stay unchanged. |
| Regression risk | Low to medium. Different applicants for the same animal must still be accepted, which K-06A placement tests rely on. The two web tests above must be updated in the same change, before the rule is implemented, so the suite stays green. |

### CR-02 Closing an animal to new applications

| Item | Record |
|---|---|
| Source | Open question Q8 in Requirements.md section 13. Raised as CR-02 in K-13 preparation by Efe, 20 December 2026 |
| Date recorded here | 22 December 2026, updated 23 December 2026 |
| Old rule | Availability is fixed in `ShelterCatalog`. Staff cannot make an animal unavailable. Suspension is not supported and the transition is refused (state model, Q8). |
| First proposal | Staff mark an animal unavailable and its Submitted applications are closed with a reason. **Not agreed.** |
| Revised rule | Authorized staff can temporarily close an available animal to applications and reopen it. New applications are refused while it is closed. Its Submitted applications are kept as Submitted. They cannot be approved until the animal is reopened. |
| Reason | Staff cannot stop new applications without making a placement. |
| Decision | **Agreed with this change on 22 December 2026** (Q8). Implemented in K-17, [PR #57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57). Evidence: [K-17](tdd/K-17.md). |
| Affected rules | SR-01, SR-02, SR-08, BR-01, state model, decision table rows 4 and 9 (row numbers of Requirements.md 1.1) |

The client did not decide these points. K-17 uses these team assumptions:

1. Applicants see that the animal is temporarily closed to new applications. They see
   no reason and no staff ID.
2. Staff may still reject a kept application while the animal is closed, because the
   decision only blocks approval.
3. Staff do not enter a reason. The staff page shows who closed the animal and when.

Impact:

| Area | Change |
|---|---|
| Requirements | SR-01 and BR-01 refer to a stored availability that staff can change. SR-02 refuses applications while closed. SR-08 refuses approval of a kept application while closed. State model gains Available → Closed to applications → Available, with application states unchanged. New system requirement for the staff action, linked to SR-06 and SR-07. New form specification FS-03. Q8 closed. **SR-11 does not change**: closing the animal closes no application. |
| Acceptance tests | New T8: staff close an animal that has two Submitted applications. Both stay Submitted, the catalog shows the animal as closed, a new application is refused and approving either kept application is refused, also after a restart. After reopening, one can be approved and the placement closes the other as today. Without staff authority, nothing changes. |
| Code | Availability must be stored instead of read from the fixed catalog. New staff action to close and reopen. `Decide` must refuse approval while the animal is closed, inside the same lock as the placement check. |
| Data | New stored availability records. The data format version (K-08B) must increase, so rollback to older packages is refused as designed. No new application status and no new closing reason are needed. |
| Regression risk | Medium to high. It touches the catalog, submission, approval and rollback. It is smaller than the first proposal because no applications are closed. It needs about one day and should be a card of its own. |

### CR-03 Making an animal available again

| Item | Record |
|---|---|
| Source | Independent review finding IR-04, open question Q10 |
| Date recorded here | 23 December 2026 |
| Old rule | Approval is final. An adopted animal cannot become available again. |
| Revised rule | If the approved applicant does not come or withdraws, authorized staff can make the animal available again. Applications closed by the placement stay closed. |
| Decision | **Agreed on 23 December 2026** (Q10). Implemented in K-18. |
| Affected rules | SR-09, SR-10, SR-11, UR-05, state model |

First impact view: Adopted is derived from the Approved application, so that
application needs a new transition out of Approved. A new stored status would
raise the data format version (K-08B). Regression risk is medium to high,
because the change touches the single placement rule. The status name, the text
the applicant sees and whether staff enter a reason are open. A full analysis
belongs to the new card.

#### CR-03 full analysis (K-18)

Analysed by Ayça for [K-18](https://github.com/Erbangurcan/OnlinePetAdoption/issues/49) on 24 December 2026, before any code. It builds on K-17 (CR-02, [PR #57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57), merged on 25 December), which added closures and data format 5.

**How a placement works today.** An animal is placed when one of its applications is Approved (`IsPlaced`). Approval closes the other Submitted applications with a reason (SR-11). Nothing can leave Approved.

**Proposed rule.** Authorized staff can cancel a placement when the approved applicant withdraws or does not come. The Approved application moves to a new final status, the animal is no longer placed and becomes available again. The applications closed by that placement stay Closed. New applications, and a new placement, are then possible.

| Item | Proposal | Status |
|---|---|---|
| Where the change is stored | A new application status after Approved, with a history entry (status, time, reviewer, reason). No separate store: the placement is the Approved application, so cancelling it is a status change. | Design decision (K-18) |
| Status name | `Cancelled` | Confirmed in the client role on 25 December (#49) |
| Reason | Staff must choose one of two reasons: "The applicant withdrew." or "The applicant did not come." No free text, because Q10 names exactly these two cases. | Confirmed in the client role on 25 December (#49) |
| What the applicant sees | Status Cancelled and the chosen reason, no staff ID (SR-12) | Confirmed in the client role on 25 December (#49) |
| Same applicant applies again | Allowed. CR-01 (BR-05) blocks only a second Submitted application, so neither the cancelled applicant nor the applicants whose applications were closed are refused. | Confirmed in the client role on 25 December (#49) |
| Who can cancel | Staff only, checked before the application is read (SR-07) | Follows SR-07 |
| Refused cases | Not staff; application not Approved (Submitted, Rejected, Closed, Cancelled); unknown application (404). Nothing changes. | Follows SR-07, SR-08, SR-13 |
| Closed applications | Stay Closed with their original reason | Decided (Q10) |
| Closure by staff (CR-02) | A placed animal cannot be closed today. After a cancellation, staff can close it like any available animal. | Follows K-17 |
| Concurrency | Cancelling, approving, submitting and closing use the same lock, so a cancellation and a new approval cannot overlap. There is at most one Approved application per animal at any time. | Follows SR-10 |
| Data format | A new status value cannot be read by an older release, so the data format version increases from 5 to 6. Rollback then refuses older packages. | Agreed by Efe on #49 |

**Requirement changes** (for Efe, K-03 owner):

| Item | Change |
|---|---|
| SR-09 | A placement is the Approved application until it is cancelled. |
| SR-10 | At most one *active* placement per animal; a cancelled placement does not count. |
| SR-11 | Unchanged. Add that cancelling a placement does not reopen the applications it closed. |
| SR-12 | The cancellation is a status change with reviewer and reason. |
| New SR-14 | Staff can cancel an Approved application with a reason; the animal becomes available again. |
| UR-05 | A placement is final unless staff cancel it after a withdrawal or no-show. |
| State model | Add `Approved --> Cancelled : Cancel [staff, reason]`. |
| Assumptions (Requirements 2.8) | Remove "A placement cannot be undone in the system until CR-03 is implemented". |
| New acceptance test T9 | Cancel a placement, then a new application and a new placement succeed; the closed applications stay Closed; repeated or unauthorized cancellation changes nothing; also after a restart. |

**Decisions.** The four open points were asked on [#49](https://github.com/Erbangurcan/OnlinePetAdoption/issues/49) on 24 December. Efe agreed with all four the same day. Erban confirmed them in the client role (simulated adoption coordinator) on 25 December, so they are recorded as confirmed follow-up decisions to Q10. Efe adds the final requirement wording in K-21. The requirement changes above are proposals for K-21.

### CR-04 Letter case in applicant IDs

| Item | Record |
|---|---|
| Source | Independent review finding IR-02, open question Q11 |
| Date recorded here | 23 December 2026 |
| Old rule | The duplicate check from CR-01 compares applicant IDs exactly, so `A101` and `a101` count as two applicants (team assumption). |
| Revised rule | Applicant IDs that differ only in letter case are the same applicant. |
| Reason | The same person should not count as two applicants. |
| Decision | **Agreed on 23 December 2026** (Q11). Implemented in this card. |
| Affected rules | SR-04, BR-05, CR-01 |

Acceptance criterion: given a Submitted application, when the same applicant ID
is entered in another letter case for the same animal, then the request is
refused, nothing new is stored, and this still holds after a restart.

| Area | Change |
|---|---|
| Code | `AdoptionApplicationService.Submit` compares IDs with `StringComparison.OrdinalIgnoreCase`. The result does not depend on the server language, which matters for the letter I in Turkish. |
| Existing tests | `Submit_ApplicantIdDifferingOnlyInCase_IsAccepted` checked the old team assumption. It is replaced on purpose, because that behavior is no longer required. |
| Data | No format change. The ID is stored and shown as it was typed. Applications stored before the change stay unchanged. |
| Regression risk | Low. One comparison changes. IDs that differ in more than letter case are still different applicants. |

## 3. Order and progress

CR-01 first, then CR-04: both are small and change no data format. CR-02 and
CR-03 are separate cards.

CR-02 was implemented in K-17 ([PR #57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57)) and CR-03 in K-18 ([PR #63](https://github.com/Erbangurcan/OnlinePetAdoption/pull/63), TDD record in [tdd/K-18.md](tdd/K-18.md)).

| Step | CR-01 |
|---|---|
| 1. Link the affected rule and acceptance criterion | SR-04, FS-01, T7 (section 2.1) |
| 2. Give the competing applications in the two web tests their own applicant ID, suite still green | Done in this card |
| 3. Commit failing regression tests (Red) | Done in this card |
| 4. Implement the revised rule (Green) | Done in this card |
| 5. Run the full test suite and CI | Done in this card, linked on #12 |
| 6. Update Requirements.md | Proposed in section 4. Efe adds it in K-03, because draft PR #36 already rewrites that file |

Regression tests for CR-01:

| Test | Checks |
|---|---|
| `Submit_SameApplicantWithSubmittedApplication_IsRefusedWithoutSaving` | T7 in the service: refused, one stored application |
| `Submit_SameApplicantAfterRejection_IsAccepted` | Team assumption: a rejection does not block |
| `Submit_SameApplicantForAnotherAnimal_IsAccepted` | The rule is per animal |
| `ConcurrentDuplicateSubmissions_StoreExactlyOneApplication` | 100 runs of two parallel submissions by the same applicant |
| `SubmitDuplicateApplication_IsRefusedWithMessageAndStaysRefusedAfterRestart` | T7 on the web: 409, message, nothing stored, still refused after a restart |

CR-04 followed the same steps: failing tests first (Red), then the comparison
(Green), then the full suite.

| Test | Checks |
|---|---|
| `Submit_ApplicantIdDifferingOnlyInCase_IsRefusedWithoutSaving` | `A101`/`a101` and `applicant-001`/`APPLICANT-001`: refused, one stored application, ID kept as typed |
| `SubmitDuplicateApplication_WithDifferentLetterCase_IsRefusedAfterRestart` | Web: 409 and message after a restart, nothing stored |

## 4. Requirement changes for K-03

CR-01: proposed wording for Requirements.md. Efe adds it in
[PR #42](https://github.com/Erbangurcan/OnlinePetAdoption/pull/42) (version 1.1):

- **SR-04** Statement: "The system shall give each accepted application a unique
  reference and the status Submitted. It shall refuse an application when the same
  applicant already has a Submitted application for the same animal." Verification:
  T7 and the CR-01 tests above.
- **BR-05** "An applicant shall have at most one Submitted application per animal."
  Related: SR-04.
- **Decision table**, new row before row 5: "Same applicant already has a Submitted
  application for this animal | Refuse (409), store nothing | SR-04".
- **FS-01** Requires: "The applicant has no Submitted application for this animal."
  Errors: "Duplicate active application: 409."
- **Acceptance tests**: add T7 from section 2.1.
- **Q9**: closed by CR-01. Record the team assumption about applying again after a
  rejection from section 2.1.

CR-04: for the version after that:

- **SR-04** Statement, add: "Applicant IDs that differ only in letter case are the
  same applicant." Verification: add the two CR-04 tests from section 3.
- **Q11** and the CR-04 entry in the change request log: implemented.
- Remove the note that the code still compares IDs exactly.

## 5. Review

- Reviewer: Efe (K-07 card), as owner of K-13 and K-03.
- Please check that the recorded decisions and the team assumptions are stated
  correctly, and that the CR-03 and CR-04 parts match the answers on PR #29.

## 6. AI assistance

Claude (Anthropic) compared the change requests with the decisions, requirements
and code, drafted this analysis and wrote the CR-01 and CR-04 tests and code. Anıl
reviewed it.
The analysis contains no client feedback of its own: decisions are quoted from
the K-13 session log.
