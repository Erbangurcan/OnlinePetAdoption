# K-07 | Change analysis

- Card: K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)). Owner: Anıl Güler.
- Baseline: [Requirements.md](Requirements.md) version 0.4 and the code on `main` at `b320b98`.
- Change requests: CR-01 and CR-02 from K-13
  ([draft PR #29](https://github.com/Erbangurcan/OnlinePetAdoption/pull/29), `docs/ValidationEvidence.md`).
- Status: **CR-01 agreed and implemented in this card. CR-02 agreed with a
  change, planned as a separate card.**

## 1. Decisions

The first version of this analysis (PR #35) was written while the decisions were
pending. They were recorded on 22 December 2026:

- Simulated client session: K-13 session log, PR #29 revision `54a0512`,
  section 4. The client role was played by Erban Gürcan, a team member, with AI
  assistance. It is not outside feedback and not the independent review.
- Sent to K-07 by Efe on #12 on 22 December 2026, with the affected rules and
  the acceptance criterion for CR-01.

| ID | Recorded decision | Points the client did not decide |
|---|---|---|
| CR-01 | The same applicant cannot have more than one active application for the same animal. | Letter case and applying again after a rejection. The team assumptions in 2.1 stay in use. |
| CR-02 | Authorized staff can temporarily close an animal to applications. Existing applications are kept, but cannot be approved until the animal is reopened. | The text an applicant sees while the animal is closed. |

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
| Letter case | IDs are compared exactly, after the spaces the form already trims | Applicant IDs are not normalized anywhere else. |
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
| Decision | **Agreed with this change on 22 December 2026** (Q8). Not implemented. Planned as a separate card. |
| Affected rules | SR-01, SR-02, SR-08, BR-01, state model, decision table rows 4 and 8 |

Open before implementation:

1. The text an applicant sees while the animal is closed. The client did not decide it.
2. Whether staff may still reject a kept application while the animal is closed.
   The decision only blocks approval. Team assumption: rejection stays allowed.
3. Whether closing needs a reason that staff enter. The decision does not ask for one.

Impact:

| Area | Change |
|---|---|
| Requirements | SR-01 and BR-01 refer to a stored availability that staff can change. SR-02 refuses applications while closed. SR-08 refuses approval of a kept application while closed. State model gains Available → Closed to applications → Available, with application states unchanged. New system requirement for the staff action, linked to SR-06 and SR-07. New form specification FS-03. Q8 closed. **SR-11 does not change**: closing the animal closes no application. |
| Acceptance tests | New T8: staff close an animal that has two Submitted applications. Both stay Submitted, the catalog shows the animal as closed, a new application is refused and approving either kept application is refused, also after a restart. After reopening, one can be approved and the placement closes the other as today. Without staff authority, nothing changes. |
| Code | Availability must be stored instead of read from the fixed catalog. New staff action to close and reopen. `Decide` must refuse approval while the animal is closed, inside the same lock as the placement check. |
| Data | New stored availability records. The data format version (K-08B) must increase, so rollback to older packages is refused as designed. No new application status and no new closing reason are needed. |
| Regression risk | Medium to high. It touches the catalog, submission, approval and rollback. It is smaller than the first proposal because no applications are closed. It needs about one day and should be a card of its own. |

## 3. Order and CR-01 progress

CR-01 first: it is small and changes no data format. CR-02 is a separate card.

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
| `Submit_ApplicantIdDifferingOnlyInCase_IsAccepted` | Team assumption: exact comparison |
| `ConcurrentDuplicateSubmissions_StoreExactlyOneApplication` | 100 runs of two parallel submissions by the same applicant |
| `SubmitDuplicateApplication_IsRefusedWithMessageAndStaysRefusedAfterRestart` | T7 on the web: 409, message, nothing stored, still refused after a restart |

## 4. Requirement changes for K-03

Proposed wording for Requirements.md, for Efe to add with a new version:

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
- **Q9**: closed by CR-01. Record the two team assumptions from section 2.1.

## 5. Review

- Reviewer: Efe (K-07 card), as owner of K-13 and K-03.
- Please check that the recorded decisions and the team assumptions are stated
  correctly, and that the CR-02 part matches the agreed change.

## 6. AI assistance

Claude (Anthropic) compared CR-01 and CR-02 with the decisions, requirements and
code, drafted this analysis and wrote the CR-01 tests and code. Anıl reviewed it.
The analysis contains no client feedback of its own: decisions are quoted from
the K-13 session log.
