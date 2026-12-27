# Software Requirements Specification

## 1. Project Information

- Project: Online Pet Adoption Site (Topic 16)
- Methodology: Kanban
- Work items: K-03 (first baseline), K-21 (final update)
- Version: 1.4
- Status: Final baseline with CR-01 to CR-04. Requirements covered by a recorded client decision are Validated, the others stay Draft.
- Prepared by: Efe Şamil Sarıgül
- Baseline revision of the code: `main` at `aceaf98`

## 2. Introduction

The system supports one animal shelter in managing adoption applications and placements. Applicants browse animals and submit applications. Authorized staff review applications and record decisions. Adopter assessment and the physical handover happen outside the system.

### 2.1 Scope

In scope: animal listing, application submission, staff sign-in and review, placement and its cancellation, temporary closure of an animal, and application history.

Out of scope: automated applicant scoring, external identity verification, payments and notifications.

### 2.2 Sources

| Code | Source |
|---|---|
| D1 | Course brief, Topic 16 |
| D3 | [Kickoff](OnlinePetAdoption_Kickoff.md) |
| K-01 | [Requirements and decision register](RequirementsDecisions.md), [stakeholder analysis](StakeholderAnalysis.md), [document analysis](DocumentAnalysis.md) |
| CODE | Implementation and tests on `main` at `aceaf98` |
| SCN | Walkthroughs A to E in the [client scenario](ClientScenario.md) |

Simulated client decisions were recorded on 22 December 2026 in K-13 (`docs/ValidationEvidence.md`, [PR #29](https://github.com/Erbangurcan/OnlinePetAdoption/pull/29)). A team member played the client role with AI assistance. A reviewer from outside the team commented on version 0.8 on 23 December 2026 (section 5 of the same record). On the same day the client role confirmed the record and answered Q10 and Q11 in PR #29. On 25 December 2026 it confirmed four follow-up points of CR-03 on [#49](https://github.com/Erbangurcan/OnlinePetAdoption/issues/49).

### 2.3 Classification

- Level: User or System
- Nature: Functional or Non-functional
- Domain: a rule that comes from the Topic 16 shelter constraints

### 2.4 Status Values

- Draft: not covered by a recorded client decision yet
- Draft (implemented): as Draft, but implemented and covered by tests on `main`
- Validated: covered by a decision of the simulated client role, and no finding of the independent review is open against the statement

### 2.5 Glossary

| Term | Meaning |
|---|---|
| Animal | A catalog record with a name, species, description and availability |
| Applicant | A person who applies to adopt an animal, identified by an applicant ID |
| Application (case) | One applicant's request for one animal |
| Reference | The unique identifier of an application, part of the receipt address |
| Receipt | The page that shows an applicant the status and history of one application |
| Authorized staff | A person signed in with a configured staff account |
| Decision | A staff approval or rejection of a Submitted application |
| Placement | The link between an animal and its single Approved application. It is active until staff cancel it |
| Competing application | Another Submitted application for the same animal |
| Closed | Final status of a competing application after the animal is placed. It is not a rejection |
| Cancelled | Final status of an application whose placement was cancelled, because the applicant withdrew or did not come |
| Available, Unavailable, Adopted | Animal states: open for applications, not open, or placed |
| Temporarily closed | Animal state set by staff. The animal takes no new applications and no approvals until staff reopen it |
| HTTP 404 | The answer of a web server when the requested page or record does not exist |
| HTTP 409 | The answer of a web server when a request is refused because it conflicts with the current state, for example an adopted animal |
| JSON file | The text file in which the application stores its records |
| PR (pull request) | A proposed change that another team member reviews before it is accepted |
| CI | Automatic build and tests that run for every proposed change |

### 2.6 Interfaces

The system has a web interface for people and a health endpoint for operators. It does not connect to external systems.

| Interface | Used by | Input | Outcome | Requirements |
|---|---|---|---|---|
| `GET /` | Applicant | None | Animal catalog | SR-01 |
| `GET`, `POST /animals/{animalId}/apply` | Applicant | Applicant ID, 1 to 64 characters | Redirect to the receipt, validation message, 404 or 409 | SR-02, SR-03, SR-04 |
| `GET /applications/{id}` | Applicant | Reference | Status, closure reason and history, or 404 | SR-05, SR-11, SR-12 |
| `GET`, `POST /staff/signin` | Staff | Staff ID and access code | Staff session or error message | SR-06 |
| `GET /staff`, `POST` approve or reject | Authorized staff | Reference | Updated list, sign-in page, 404 or 409 | SR-07 to SR-12 |
| `POST /staff` cancel placement | Authorized staff | Reference and one of two reasons | Updated list, sign-in page, 400, 404 or 409 | SR-07, SR-14 |
| `POST /staff` close or reopen an animal | Authorized staff | Animal ID | Updated list, sign-in page, 404 or 409 | SR-07, SR-15 |
| `GET /health` | Operator, CI | None | `Healthy` | Operation |
| `Adoptions:StoragePath`, `Staff:Accounts` | Operator | Configuration values | Storage location and staff accounts | SR-05, SR-06 |
| JSON store | Application only | Applications with history, closed animals | Two files, `applications.json` and `applications.closures.json`. Format version 6 in `data-format-version.txt` | SR-05, NFR-03 |

### 2.7 Architecture

Responsibilities, component interfaces and the main design decisions are in [Architecture.md](Architecture.md).

### 2.8 Assumptions

- All records are synthetic. Applicant IDs are demo values and are not verified.
- One application instance runs at a time (AD-01 and AD-02 in [Architecture.md](Architecture.md)).
- Applicants have no account. A person who has the application link may open the receipt (Q7).
- Applicant IDs that differ only in letter case are the same applicant (Q11). IDs are stored and shown as typed.
- An applicant may apply again after a rejection. This was not decided in the client session.
- Applicant IDs are not verified, so the refusal of a duplicate shows that the entered ID already has a Submitted application for that animal.
- Applicants open their link to see the result, because notifications are out of scope.
- Staff may still reject an application while the animal is closed, because the decision on CR-02 blocks only approval. This was not decided in the client session.
- Applicants see that an animal is temporarily closed, but no reason and no staff ID. Staff do not enter a reason. This was not decided in the client session.
- Reopening an animal removes the closure record, so earlier closures are not kept.
- A cancelled placement cannot be restored. Staff approve a new application instead.

## 3. Stakeholders

| Stakeholder | Uses the system? | Goal |
|---|---|---|
| Adoption Coordinator (client representative) | Yes | Set shelter policy and approve requirement changes |
| Shelter staff member | Yes | Review cases quickly and keep a reliable record |
| Applicant | Yes | Get a receipt and a clear outcome, keep personal data private |
| Foster caregiver | No (indirect) | Avoid preparing one animal for two handovers |
| Independent requirements reviewer | No | Find missing cases and ambiguous rules |

Details and conflicts are in the [stakeholder analysis](StakeholderAnalysis.md).

## 4. User Requirements

### UR-01
- Statement: Applicants shall be able to see which animals are open for applications.
- Classification: User, Functional
- Source: D1, K01-R1
- Rationale: Applicants decide before filling in a form.
- Priority: High
- Dependencies: None
- Status: Validated (implemented)
- Version: 1.0
- Verification Method: Acceptance test, walkthrough A

### UR-02
- Statement: Applicants shall be able to submit an adoption application for an available animal and receive a reference.
- Classification: User, Functional, Domain
- Source: D1, D3 UR-01, K01-R2
- Rationale: Submission starts the adoption workflow.
- Priority: High
- Dependencies: UR-01
- Status: Draft (implemented)
- Version: 0.2
- Verification Method: Acceptance test, walkthroughs A and B

### UR-03
- Statement: Applicants shall be able to check the status of their application with its reference.
- Classification: User, Functional
- Source: K01-R6, Q7
- Rationale: Applicants need a clear outcome.
- Priority: Medium
- Dependencies: UR-02
- Status: Validated (implemented, access by reference agreed in Q7)
- Version: 1.0
- Verification Method: Acceptance test

### UR-04
- Statement: Authorized staff shall be able to approve or reject submitted applications.
- Classification: User, Functional, Domain
- Source: D1, D3 SR-01, K01-R3
- Rationale: Staff make adoption decisions.
- Priority: High
- Dependencies: UR-02
- Status: Validated (implemented)
- Version: 1.0
- Verification Method: Acceptance tests T1 and T2

### UR-05
- Statement: An approved application shall result in exactly one finalized placement for the animal. The placement stays final unless authorized staff cancel it because the applicant withdrew or did not come.
- Classification: User, Functional, Domain
- Source: D1, D3 SR-02, K01-R4, DEC-01, Q10 (CR-03)
- Rationale: An animal can be placed with only one adopter.
- Priority: High
- Dependencies: UR-04
- Status: Validated (implemented, cancellation added in K-18)
- Version: 1.3
- Verification Method: Acceptance tests T4, T5 and T9

### UR-06
- Statement: Authorized staff shall be able to see who changed an application, when, and to which status.
- Classification: User, Functional, Domain
- Source: D1, K01-R6
- Rationale: Decisions must be traceable.
- Priority: Medium
- Dependencies: UR-04
- Status: Draft (implemented)
- Version: 0.2
- Verification Method: Acceptance test T6

### UR-07
- Statement: Authorized staff shall be able to close an animal to applications temporarily and open it again.
- Classification: User, Functional, Domain
- Source: Q8 (CR-02)
- Rationale: Staff need to stop new applications, for example during medical care, without placing the animal.
- Priority: Medium
- Dependencies: UR-01, UR-04
- Status: Validated (implemented in K-17)
- Version: 1.3
- Verification Method: Acceptance test T8

## 5. System Requirements

### SR-01
- Statement: The system shall list each animal with its name, species, description and availability (Available, Unavailable, Temporarily closed or Adopted), and shall link only available animals to the application form.
- Classification: System, Functional
- Refines: UR-01
- Source: K01-R1, CR-02, CR-03, CODE
- Rationale: Applicants should not open forms they cannot submit.
- Priority: High
- Dependencies: None
- Status: Validated (implemented)
- Version: 1.3
- Verification Method: T8, `Catalog_ListsAnimalsAndLinksOnlyAvailableAnimalsToApplicationForms`, `ClosedAnimal_IsShownInTheCatalogWithoutAnApplicationForm`

### SR-02
- Statement: The system shall refuse a submission for an unavailable, temporarily closed or adopted animal with HTTP 409 and for an unknown animal with HTTP 404, without storing an application.
- Classification: System, Functional, Domain
- Refines: UR-02
- Source: K01-R2, Q3, Q8 (CR-02), CODE
- Rationale: Prevent applications that cannot be accepted.
- Priority: High
- Dependencies: SR-01
- Status: Validated (implemented)
- Version: 1.3
- Verification Method: T8, `Submit_ForUnavailableAnimal_RejectsWithoutSaving`, `SubmitUnavailableApplication_RejectsWithoutSaving`, `Close_RefusesNewApplicationsForThatAnimalOnly`, walkthrough B

### SR-03
- Statement: The system shall remove spaces at the start and end of the applicant ID, shall require the remaining ID to have 1 to 64 characters, and shall show a validation error without storing an application when the ID is blank or too long.
- Classification: System, Functional
- Refines: UR-02
- Source: K01-R2, walkthrough A, CODE
- Rationale: Every application must belong to an identifiable applicant.
- Priority: High
- Dependencies: SR-02
- Status: Draft (implemented, padded IDs fixed in K-16 as DEF-02)
- Version: 0.7
- Verification Method: `Submit_WithInvalidApplicantId_ShowsErrorAndStoresNothing`, `Submit_WithApplicantIdAtValidLength_IsStoredAfterRestart`, `Submit_With64CharactersAndASpaceOnEachSide_IsStoredAs64Characters`

### SR-04
- Statement: The system shall give each accepted application a unique reference and the status Submitted. It shall refuse an application when the same applicant already has a Submitted application for the same animal. Applicant IDs that differ only in letter case are the same applicant.
- Classification: System, Functional
- Refines: UR-02, UR-03
- Source: K01-R2, CR-01 (client decision of 22 December 2026), CR-04 (client decision of 23 December 2026), CODE
- Rationale: Cases must be referenced unambiguously, and duplicates add noise to the staff queue.
- Priority: High
- Dependencies: SR-02, SR-03
- Status: Validated (implemented, CR-01 and CR-04 added in K-07)
- Version: 1.2
- Verification Method: T7, `Submit_ForAvailableAnimal_SavesApplicationAsSubmitted`, `Submit_SameApplicantWithSubmittedApplication_IsRefusedWithoutSaving`, `ConcurrentDuplicateSubmissions_StoreExactlyOneApplication`, `SubmitDuplicateApplication_IsRefusedWithMessageAndStaysRefusedAfterRestart`, `Submit_ApplicantIdDifferingOnlyInCase_IsRefusedWithoutSaving`, `SubmitDuplicateApplication_WithDifferentLetterCase_IsRefusedAfterRestart`

### SR-05
- Statement: The system shall store applications, decisions, history and closed animals so that they are unchanged after an application restart.
- Classification: System, Functional
- Refines: UR-02, UR-03, UR-06
- Source: K01-R2, K01-R6, CODE (JSON file storage)
- Rationale: Records must not be lost.
- Priority: High
- Dependencies: None
- Status: Draft (implemented)
- Version: 1.3
- Verification Method: `SubmitAvailableApplication_CanReadSubmittedReceiptAfterRestart`, `Approve_AfterRejection_ReturnsConflictAndStaysRejectedAfterRestart`, `Closure_AfterRestart_StillRefusesApplicationsAndApproval`, `Cancellation_AfterRestart_KeepsStatusReasonAndAvailability`

### SR-06
- Statement: The system shall open staff pages only for users signed in with a configured staff account and shall refuse invalid credentials.
- Classification: System, Functional, Domain
- Refines: UR-04
- Source: K01-R3, CODE
- Rationale: Decisions need an authenticated staff identity.
- Priority: High
- Dependencies: None
- Status: Validated (implemented)
- Version: 1.0
- Verification Method: `SignIn_WithInvalidCredentials_DoesNotOpenStaffPages`

### SR-07
- Statement: The system shall refuse an approval, a rejection, a placement cancellation, or the closing or reopening of an animal by a user without staff authority before disclosing case details, and shall leave the stored data unchanged.
- Classification: System, Functional, Domain
- Refines: UR-04
- Source: D1, D3 SR-01, K01-R3, CR-02, CR-03, decision table row 1
- Rationale: Only the shelter may decide.
- Priority: High
- Dependencies: SR-06
- Status: Validated (implemented)
- Version: 1.3
- Verification Method: T1, `Approve_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted`, `Reject_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted`, `Approve_ForUnknownApplication_ChecksAuthorityBeforeExistence`, `CloseAndReopen_WithoutStaffAuthority_ChangeNothing`, `Cancel_ByNonStaff_IsRefusedBeforeTheCaseIsReadAndChangesNothing`, `Cancellation_WithoutStaffAuthority_ChangesNothing`

### SR-08
- Statement: The system shall accept an approval or rejection only for an application in status Submitted, and shall refuse an approval while the animal is temporarily closed. It shall refuse any transition that is not in the state model with HTTP 409, without changing stored data.
- Classification: System, Functional, Domain
- Refines: UR-04
- Source: D1, K01 state model, Q8 (CR-02), decision table rows 7, 8 and 14
- Rationale: Status changes must follow defined rules.
- Priority: High
- Dependencies: SR-07
- Status: Draft (implemented; the rule for closed animals is a client decision, Q8)
- Version: 1.3
- Verification Method: T2, T8, `Approve_ForRejectedApplication_IsRefused`, `Decisions_ForApprovedApplication_AreRefused`, `Close_KeepsSubmittedApplicationsAndRefusesTheirApproval`, `Reject_WhileClosed_IsAllowed`

### SR-09
- Statement: When authorized staff approve a Submitted application for an available animal that is not placed and not temporarily closed, the system shall in one operation set the application to Approved, set the animal to Adopted and store one placement linking the animal to the application. The placement is active while the application is Approved.
- Classification: System, Functional, Domain
- Refines: UR-05
- Source: K01-R4, DEC-01, Q5, Q8, Q10
- Rationale: Staff finish a placement with one action.
- Priority: High
- Dependencies: SR-05, SR-08
- Status: Validated (implemented in K-06A, the placement is the single Approved application)
- Version: 1.3
- Verification Method: `Approve_SecondApplicationForPlacedAnimal_IsRefusedAndStaysSubmitted`, `Catalog_AfterPlacement_ShowsAdoptedAndRefusesNewApplicationsAfterRestart`

### SR-10
- Statement: The system shall store at most one active placement per animal. It shall recheck eligibility when writing, so that overlapping or repeated approvals, closures and cancellations cannot create a second one.
- Classification: System, Functional, Domain
- Refines: UR-05
- Source: D1, D3 SR-02, K01-R4, CR-02, CR-03
- Rationale: An animal can only be placed with one adopter at a time.
- Priority: High
- Dependencies: SR-09
- Status: Draft (implemented in K-06A, extended in K-17 and K-18)
- Version: 1.3
- Verification Method: T4, T5, `ConcurrentApprovals_ForTheSameAnimal_CreateExactlyOnePlacement`, `Submit_ForPlacedAnimal_IsRefusedWithoutSaving`, `Placement_AfterRestart_StillBlocksNewApplicationsAndApprovals`, `ConcurrentCloseAndApproval_LetExactlyOneSucceed`, `CancellationRacingANewPlacement_KeepsAtMostOnePlacement`

### SR-11
- Statement: When a placement is stored, the system shall close the other Submitted applications for that animal with the reason "Closed because this animal was adopted". They shall stay Closed when the placement is cancelled. A rejection shall change only the rejected application.
- Classification: System, Functional, Domain
- Refines: UR-05
- Source: K01-R5, DEC-02, Q6, Q10
- Rationale: Competing applicants need a clear outcome that differs from a rejection.
- Priority: Medium
- Dependencies: SR-09
- Status: Validated (implemented in K-06A, reason display fixed in DEF-01)
- Version: 1.3
- Verification Method: T3, T4, T9, `Approve_ClosesOtherSubmittedApplicationsForTheSameAnimalOnly`, `Reject_ByStaff_ChangesSubmittedApplicationToRejected`, `Receipt_ForApplicationClosedByPlacement_ShowsReasonAsClosed`, `StaffPage_ForApplicationClosedByPlacement_ShowsReasonAsClosed`, `Cancel_ByStaff_MakesTheAnimalAvailableAndKeepsClosedApplicationsClosed`

### SR-12
- Statement: The system shall record each status change with the new status and timestamp, for staff actions the reviewer ID, and for a closed or cancelled application the reason. It shall show the reason to the applicant and the reviewer ID to staff only.
- Classification: System, Functional, Domain
- Refines: UR-03, UR-06
- Source: K01-R6, DEC-03, Q7, CR-03, CODE
- Rationale: Decisions must be traceable while applicant data stays private.
- Priority: Medium
- Dependencies: SR-05, SR-08
- Status: Validated (implemented; a separate previous status field is not stored)
- Version: 1.3
- Verification Method: T6, `DecisionHistory_AfterRestart_NamesTheReviewerOnlyToStaff`, `ApplicationHistory_DisplaysEventsInChronologicalOrderAfterRestart`, `TwoApplicantsForOneAnimal_AfterApprovalAndRestart_EachReceiptShowsOnlyItsOwnOrderedEvents`, `Cancel_AddsOneHistoryEntryWithReviewerAndReason`

### SR-13
- Statement: The system shall answer a request for an unknown application reference with HTTP 404, without showing details of any application and without changing stored data.
- Classification: System, Functional
- Refines: UR-03, UR-04
- Source: Decision table row 2, IR-08 in the independent review, CODE
- Rationale: A mistyped or invented reference needs a clear and safe answer.
- Priority: Medium
- Dependencies: SR-04
- Status: Draft (implemented, receipt page test added in K-20)
- Version: 1.3
- Verification Method: T11, `Receipt_ForUnknownApplication_ReturnsNotFoundWithoutChangingData`, `Approve_ByStaff_ShowsApprovedOnTheReceipt` (staff decisions)

### SR-14
- Statement: When authorized staff cancel an active placement with one of the reasons "The applicant withdrew" or "The applicant did not come", the system shall set the Approved application to Cancelled and make the animal available again. It shall refuse a cancellation without a valid reason with HTTP 400, for an unknown application with HTTP 404 and for an application that is not Approved with HTTP 409, without changing stored data.
- Classification: System, Functional, Domain
- Refines: UR-05
- Source: Q10 (CR-03, IR-04), follow-up decisions of 25 December 2026 on #49
- Rationale: An animal must not stay blocked when the adoption does not happen.
- Priority: High
- Dependencies: SR-07, SR-09, SR-12
- Status: Validated (implemented in K-18)
- Version: 1.3
- Verification Method: T9, `Cancel_ByStaff_MakesTheAnimalAvailableAndKeepsClosedApplicationsClosed`, `AfterCancellation_NewApplicationsAndANewPlacementSucceed`, `Cancel_WithoutAValidReason_IsRefusedAndChangesNothing`, `Cancel_ForAnApplicationThatIsNotAnActivePlacement_IsRefusedAndChangesNothing`, `Cancellation_ThatIsRepeatedUnknownOrWithoutAValidReason_IsRefused`

### SR-15
- Statement: The system shall let authorized staff close an available animal to applications and reopen it. While the animal is closed, its Submitted applications shall stay Submitted. The system shall refuse to close an animal that is unavailable, adopted or already closed, and to reopen an animal that is not closed, with HTTP 409.
- Classification: System, Functional, Domain
- Refines: UR-07
- Source: Q8 (CR-02)
- Rationale: Staff can pause an animal without losing the applications they already have.
- Priority: Medium
- Dependencies: SR-01, SR-02, SR-07, SR-08
- Status: Validated (implemented in K-17)
- Version: 1.3
- Verification Method: T8, `Close_KeepsSubmittedApplicationsAndRefusesTheirApproval`, `Reopen_AllowsNewApplicationsAndApprovalOfAKeptOne`, `Close_ForUnavailableOrPlacedAnimal_IsRefused`, `RepeatedCloseOrReopen_IsRefused`, `ClosedAnimal_KeepsApplicationsAndRefusesApprovalUntilReopenedAcrossRestarts`

## 6. Non-Functional Requirements

The targets below are team proposals. The client role did not discuss them, so they stay Draft. K-24 repeats the measurements on the final revision.

### NFR-01 - Performance
- Statement: At least 95 percent of 100 sequential catalog requests shall complete within two seconds on the agreed test environment.
- Classification: System, Non-functional
- Source: Team proposal
- Rationale: Browsing should feel immediate.
- Priority: Medium
- Dependencies: SR-01
- Status: Draft (measured in K-10: 100 of 100 requests passed, with three animals on a local machine)
- Version: 0.5
- Verification Method: [Catalog timing script](../scripts/catalog_performance.py), [results](CatalogPerformance.md)

### NFR-02 - Security
- Statement: 100 percent of decision attempts without staff authority in the authorization test suite shall be refused, and none shall change stored data.
- Classification: System, Non-functional
- Source: D1, K01-R3
- Rationale: Decisions must be protected.
- Priority: High
- Dependencies: SR-06, SR-07
- Status: Draft
- Version: 0.2
- Verification Method: Automated authorization test suite

### NFR-03 - Reliability
- Statement: All successfully saved applications and decisions shall remain unchanged after ten controlled restarts.
- Classification: System, Non-functional
- Source: K01-R2, K01-R6
- Rationale: Records must survive restarts and redeployments.
- Priority: Medium
- Dependencies: SR-05
- Status: Draft (measured in K-15: no change after ten restarts)
- Version: 0.9
- Verification Method: `SavedApplicationsAndDecisions_AfterTenRestarts_StayUnchanged`, [results](ReliabilityResults.md)

### NFR-04 - Data Integrity
- Statement: In 100 repeated runs of two concurrent approvals for the same animal, exactly one approval shall succeed and at most one placement shall be stored.
- Classification: System, Non-functional
- Source: D1, K01-R4
- Rationale: Concurrency must not break the single placement rule.
- Priority: High
- Dependencies: SR-10
- Status: Draft (verified by `ConcurrentApprovals_ForTheSameAnimal_CreateExactlyOnePlacement`)
- Version: 0.4
- Verification Method: Automated concurrent integration test

### 6.1 Development Requirements

These apply to how the team works, not to what users see. They come from the course brief.

| ID | Statement | Priority | Verification |
|---|---|---|---|
| DR-01 | Every change to `main` shall go through a pull request approved by another team member. | High | Branch protection on `main`, pull request history |
| DR-02 | A pull request shall be merged only after the build and all automated tests pass. | High | Required check in GitHub Actions |
| DR-03 | A change to a core business rule shall start with a failing test. | High | Red and Green commits, records in `docs/tdd` |

## 7. Business Rules

| ID | Rule | Related requirements |
|---|---|---|
| BR-01 | An unavailable, temporarily closed or adopted animal shall not receive new applications. | SR-01, SR-02, SR-15 |
| BR-02 | Only authorized staff shall approve or reject applications, cancel a placement, or close and reopen an animal. | SR-06, SR-07, NFR-02 |
| BR-03 | An animal shall have at most one active placement. | SR-09, SR-10, NFR-04 |
| BR-04 | A refused operation shall not change applications, placements or history. | SR-02, SR-04, SR-07, SR-08, SR-14, SR-15 |
| BR-05 | An applicant shall have at most one Submitted application per animal. Letter case in the ID does not matter. | SR-04 |
| BR-06 | An application shall not be approved while its animal is temporarily closed. | SR-08, SR-15 |
| BR-07 | An application that was closed by a placement shall stay closed when the placement is cancelled. | SR-11, SR-14 |

## 8. State Model

Applications and animals have separate states. A placement links one animal to one approved application.

| Event | Application | Animal | Actor and condition |
|---|---|---|---|
| Submit | New → Submitted | Available → Available | Applicant, valid input, available animal |
| Reject | Submitted → Rejected | Available → Available | Authorized staff, this case only |
| Approve and place | Submitted → Approved | Available → Adopted | Authorized staff, animal not placed |
| Close competing cases | Other Submitted → Closed | Adopted → Adopted | System, same approval, same animal |
| Cancel placement | Approved → Cancelled | Adopted → Available | Authorized staff, with a reason |
| Close animal | No change | Available → Temporarily closed | Authorized staff |
| Reject while closed | Submitted → Rejected | No change | Authorized staff, this case only |
| Reopen animal | No change | Temporarily closed → Available | Authorized staff |

Rejected, Closed and Cancelled are terminal. Approved can only change to Cancelled. Any other transition is refused (SR-08). All five application states are implemented. Adopted is derived from the single Approved application of the animal (K-06A). Unavailable is fixed in the catalog and has no transition.

## 9. Decision Table

Rows are checked in order against the stored state. A refused operation changes nothing.

| Priority | Condition | Result | Requirement |
|---|---|---|---|
| 1 | Staff action without staff authority | Deny before disclosing case details | SR-07 |
| 2 | Animal or application does not exist | Missing-record result (404) | SR-02, SR-13 |
| 3 | Submission with invalid input | Validation error | SR-03 |
| 4 | Submission for an animal that is unavailable, temporarily closed or adopted | Refuse (409), store nothing | SR-02 |
| 5 | Same applicant already has a Submitted application for this animal | Refuse (409), store nothing | SR-04 |
| 6 | Valid submission for an available animal | Create one Submitted case, return its reference | SR-04 |
| 7 | Approval or rejection of a case outside Submitted | Refuse the transition (409) | SR-08 |
| 8 | Approval of a Submitted case while the animal is already placed or temporarily closed | Refuse (409), the case stays Submitted | SR-08, SR-10 |
| 9 | Authorized rejection of a Submitted case | Record rejection, keep other cases | SR-11 |
| 10 | Authorized approval of a Submitted case | Save approval, placement, closures and history together | SR-09, SR-10, SR-11 |
| 11 | Cancellation without a valid reason (400) or of a case outside Approved (409) | Refuse | SR-14 |
| 12 | Authorized cancellation of an Approved case with a reason | Set Cancelled, animal available again, closed cases stay closed | SR-11, SR-14 |
| 13 | Authorized closing of an available animal, or reopening of a closed one | Change only the animal. Refuse in any other animal state (409) | SR-15 |
| 14 | Any other transition | Refuse the transition | SR-08 |

The reason of a cancellation is checked before the application is looked up, so an invalid reason always gives 400.

## 10. Form-Based Specifications

### FS-01 Submit Application

| Field | Specification |
|---|---|
| Function | Submit an adoption application |
| Description | An applicant applies for one animal and receives a reference. |
| Inputs | Animal ID (route), applicant ID (form, 1 to 64 characters after spaces at both ends are removed) |
| Source | Applicant through the application form |
| Outputs | Application reference and receipt page, or an error result |
| Destination | Application store, applicant's browser |
| Action | Find the animal. Validate the applicant ID. Recheck placement, temporary closure and duplicate applications when saving. Store one application with status Submitted and one history entry. |
| Requires | The animal exists, is available, is not temporarily closed and has no active placement. The applicant has no Submitted application for this animal. |
| Pre-condition | No application is created by a refused request. |
| Post-condition | Exactly one new application with status Submitted. The stored count increases by one. |
| Side effects | None on other applications or the animal. |
| Errors | Unknown animal: 404. Blank or too long ID: validation error. Unavailable, temporarily closed or placed animal: 409. Duplicate active application: 409. Nothing is stored in any error case. |
| Requirements | SR-02, SR-03, SR-04, SR-05 |

### FS-02 Approve and Place

| Field | Specification |
|---|---|
| Function | Approve an application and finalize the placement |
| Description | Authorized staff approve one Submitted application. The animal is placed with that applicant. |
| Inputs | Application ID, signed-in reviewer |
| Source | Staff review page |
| Outputs | Updated application list, or an error result |
| Destination | Application store, staff page, applicant receipt |
| Action | Check staff authority first. Find the application. Check that it is Submitted and that its animal has no active placement and is not temporarily closed. In one save: set Approved, store the placement, close the other Submitted applications for the animal and add history entries with reviewer and time. |
| Requires | Reviewer has the Staff role. Application exists and is Submitted. Animal has no active placement and is not temporarily closed. |
| Pre-condition | At most one active placement exists for each animal. |
| Post-condition | The application is Approved. The animal is Adopted with exactly one placement. Other Submitted applications for the animal are Closed with a reason. Applications for other animals are unchanged. |
| Side effects | New applications for the animal are refused until the placement is cancelled. |
| Errors | No staff authority: refused before any case detail is read. Unknown application: 404. Not Submitted, animal already placed or temporarily closed: 409. Nothing is changed in any error case. |
| Requirements | SR-07, SR-08, SR-09, SR-10, SR-11, SR-12 |

### FS-03 Cancel Placement

| Field | Specification |
|---|---|
| Function | Cancel a placement after a withdrawal or no-show |
| Description | Authorized staff cancel an Approved application. The animal can be adopted by someone else. |
| Inputs | Application ID, one of two reasons, signed-in reviewer |
| Source | Staff review page |
| Outputs | Updated application list, or an error result |
| Destination | Application store, staff page, applicant receipt, catalog |
| Action | Check staff authority and the reason. Find the application. Check that it is Approved. In one save: set Cancelled and add a history entry with reviewer, time and reason. |
| Requires | Reviewer has the Staff role. Application exists and is Approved. The reason is "The applicant withdrew" or "The applicant did not come". |
| Pre-condition | The animal has exactly one active placement, this application. |
| Post-condition | The application is Cancelled. The animal is Available and has no active placement. Applications closed by the placement stay Closed. |
| Side effects | New applications for the animal are accepted again, also from the same applicants. |
| Errors | No staff authority: refused before any case detail is read. Missing or unknown reason: 400. Unknown application: 404. Not Approved: 409. Nothing is changed in any error case. |
| Requirements | SR-07, SR-10, SR-11, SR-12, SR-14 |

## 11. Acceptance Tests

| Test | Action | Expected result | Requirements | Status |
|---|---|---|---|---|
| T1 | Approve and reject as an applicant | Both refused, case and placements unchanged after reload | SR-07, NFR-02 | Covered by web and service tests |
| T2 | Approve a rejected case | Stays Rejected, no placement | SR-08 | Covered by web and service tests |
| T3 | Reject A while B is pending for the same animal | Only A changes, animal stays Available | SR-11 | Covered by `Reject_ByStaff_ChangesSubmittedApplicationToRejected` |
| T4 | Two authorized approvals race for one animal | One succeeds, one placement, competitor Closed, also after restart | SR-10, SR-11, NFR-04 | Covered by service tests (100 concurrent runs) and the restart test |
| T5 | Retry approval after placement, race a new submission against placement | No second placement, no new pending case survives | SR-10 | Covered by service tests and the web restart test |
| T6 | Read history after a decision and restart | Staff see ordered events with reviewer and time, applicants do not see the reviewer | SR-12 | Covered by web tests, including two applicants for one animal. A person who knows a reference can open that receipt, as agreed in Q7 |
| T7 | Submit twice as the same applicant for the same animal, also with the ID in another letter case | The second is refused with a message, nothing new is stored, also after a restart | SR-04 | Covered by service and web tests (CR-01, CR-04) |
| T8 | Close an animal with two Submitted applications, try to apply and to approve, restart, then reopen | While closed, both stay Submitted and new applications and approvals are refused. After reopening, one can be approved. Without staff authority nothing changes | SR-01, SR-02, SR-05, SR-07, SR-08, SR-15 | Covered by service, storage and web tests (CR-02) |
| T9 | Cancel a placement with a reason, restart, then apply and approve again | The application is Cancelled, the closed applications stay Closed, a new placement succeeds. Repeated or unauthorized cancellation changes nothing | SR-05, SR-07, SR-10, SR-11, SR-12, SR-14 | Covered by service, storage and web tests (CR-03) |
| T10 | Submit applicant IDs at and beyond the limits, also with surrounding spaces | 1 to 64 characters after trimming are accepted. Blank or longer IDs are refused and nothing is stored | SR-03 | Covered by web tests (K-16) |
| T11 | Open a receipt with an unknown reference | 404 without case details, stored data unchanged | SR-13 | Covered by a web test (K-20) |

## 12. Traceability

| K-01 rule | Kickoff ID | Requirements | Owner |
|---|---|---|---|
| K01-R1 | | UR-01, SR-01 | Erban (K-04) |
| K01-R2 | UR-01 | UR-02, SR-02, SR-03, SR-04, SR-05 | Erban (K-04) |
| K01-R3 | SR-01 | UR-04, SR-06, SR-07, SR-08 | Anıl (K-05) |
| K01-R4 | SR-02 | UR-05, SR-09, SR-10, SR-14 | Efe (K-06A), Ayça (K-18, SR-14) |
| K01-R5 | | SR-11 | Efe (K-06A) |
| K01-R6 | | UR-03, UR-06, SR-12, SR-13 | Erban (K-06B, K-20) |
| None, added by CR-02 (Q8) | | UR-07, SR-15 | Efe (K-17) |

### 12.1 Requirement to Scenario and Test

Scenarios are the walkthroughs in the [client scenario](ClientScenario.md). Tests are in `tests/OnlinePetAdoption.Tests`.

| Requirement | Scenario | Test |
|---|---|---|
| UR-01, SR-01 | A step 1, B step 1, D step 2 | `Catalog_ListsAnimalsAndLinksOnlyAvailableAnimalsToApplicationForms`, `ClosedAnimal_IsShownInTheCatalogWithoutAnApplicationForm` |
| UR-02, SR-02 | B steps 2–3, D step 2 | `Submit_ForUnavailableAnimal_RejectsWithoutSaving`, `SubmitUnavailableApplication_RejectsWithoutSaving`, `Close_RefusesNewApplicationsForThatAnimalOnly` |
| SR-03 | A expected outcome (blank ID) | `Submit_WithInvalidApplicantId_ShowsErrorAndStoresNothing`, `Submit_WithApplicantIdAtValidLength_IsStoredAfterRestart`, `Submit_With64CharactersAndASpaceOnEachSide_IsStoredAs64Characters` |
| SR-04 | A step 2 (T7 for duplicates) | `Submit_ForAvailableAnimal_SavesApplicationAsSubmitted`, `Submit_SameApplicantWithSubmittedApplication_IsRefusedWithoutSaving`, `ConcurrentDuplicateSubmissions_StoreExactlyOneApplication`, `SubmitDuplicateApplication_IsRefusedWithMessageAndStaysRefusedAfterRestart`, `Submit_ApplicantIdDifferingOnlyInCase_IsRefusedWithoutSaving`, `SubmitDuplicateApplication_WithDifferentLetterCase_IsRefusedAfterRestart` |
| UR-03, SR-05, NFR-03 | A steps 2–3 (restart) | `SubmitAvailableApplication_CanReadSubmittedReceiptAfterRestart`, `SavedApplicationsAndDecisions_AfterTenRestarts_StayUnchanged` |
| SR-06 | C (authorized reviewers) | `SignIn_WithInvalidCredentials_DoesNotOpenStaffPages` |
| UR-04, SR-07, NFR-02 | C step 1 | `Decision_ByApplicant_IsRefusedWithoutDisclosingTheCase`, `Approve_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted`, `CloseAndReopen_WithoutStaffAuthority_ChangeNothing`, `Cancellation_WithoutStaffAuthority_ChangesNothing` |
| SR-08 | C step 3 (retry), D step 3 | `Approve_AfterRejection_ReturnsConflictAndStaysRejectedAfterRestart`, `Decisions_ForApprovedApplication_AreRefused`, `Close_KeepsSubmittedApplicationsAndRefusesTheirApproval` |
| UR-05, SR-09 | C step 2 | `Approve_SecondApplicationForPlacedAnimal_IsRefusedAndStaysSubmitted`, `Catalog_AfterPlacement_ShowsAdoptedAndRefusesNewApplicationsAfterRestart` |
| SR-10, NFR-04 | C steps 2–3 | `ConcurrentApprovals_ForTheSameAnimal_CreateExactlyOnePlacement`, `Placement_AfterRestart_StillBlocksNewApplicationsAndApprovals`, `ConcurrentCloseAndApproval_LetExactlyOneSucceed`, `CancellationRacingANewPlacement_KeepsAtMostOnePlacement` |
| SR-11 | C steps 2 and 4 | `Approve_ClosesOtherSubmittedApplicationsForTheSameAnimalOnly`, `Reject_ByStaff_ChangesSubmittedApplicationToRejected`, `Receipt_ForApplicationClosedByPlacement_ShowsReasonAsClosed`, `StaffPage_ForApplicationClosedByPlacement_ShowsReasonAsClosed` |
| UR-06, SR-12 | E steps 1–2 (T6) | `DecisionHistory_AfterRestart_NamesTheReviewerOnlyToStaff`, `ApplicationHistory_DisplaysEventsInChronologicalOrderAfterRestart`, `TwoApplicantsForOneAnimal_AfterApprovalAndRestart_EachReceiptShowsOnlyItsOwnOrderedEvents` |
| SR-13 | None (T11) | `Receipt_ForUnknownApplication_ReturnsNotFoundWithoutChangingData`, `Approve_ByStaff_ShowsApprovedOnTheReceipt` (staff decisions) |
| UR-05, SR-14 | E steps 1–4 | `CancelledPlacement_ReopensTheAnimalAndKeepsClosedApplicationsClosedAcrossRestarts`, `AfterCancellation_NewApplicationsAndANewPlacementSucceed`, `Cancellation_ThatIsRepeatedUnknownOrWithoutAValidReason_IsRefused` |
| UR-07, SR-15 | D steps 1–4 | `ClosedAnimal_KeepsApplicationsAndRefusesApprovalUntilReopenedAcrossRestarts`, `Reopen_AllowsNewApplicationsAndApprovalOfAKeptOne`, `StaffPage_ShowsTheClosureAndOffersOnlyPossibleActions` |
| NFR-01 | None | [Catalog timing script](../scripts/catalog_performance.py) and [local results](CatalogPerformance.md) |

### 12.2 Requirement to Code, Pull Request and Release

Code is in `src/OnlinePetAdoption.Web`. `Service` means `AdoptionApplicationService`.

| Requirement | Code | Pull requests |
|---|---|---|
| UR-01, SR-01 | `ShelterCatalog`, `Pages/Index.cshtml` | [#4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4), [#16](https://github.com/Erbangurcan/OnlinePetAdoption/pull/16), [#57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57) |
| UR-02, SR-02 | `Service.Submit`, `Pages/Apply` | [#4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4), [#16](https://github.com/Erbangurcan/OnlinePetAdoption/pull/16), [#57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57) |
| SR-03 | `ApplyModel.ApplicantId`, `ApplyModel.OnPost` | [#4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4), [#38](https://github.com/Erbangurcan/OnlinePetAdoption/pull/38) |
| SR-04 | `Service.Submit` | [#4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4), [#40](https://github.com/Erbangurcan/OnlinePetAdoption/pull/40), [#43](https://github.com/Erbangurcan/OnlinePetAdoption/pull/43) |
| UR-03, SR-05, NFR-03 | `Service` (`Load`, `Save`), `Pages/Application` | [#4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4), [#37](https://github.com/Erbangurcan/OnlinePetAdoption/pull/37), [#57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57) |
| SR-06 | `StaffAccounts`, `Pages/Staff/SignIn` | [#8](https://github.com/Erbangurcan/OnlinePetAdoption/pull/8) |
| UR-04, SR-07, NFR-02 | `Service.RequireStaff`, `Program.cs` (staff folder) | [#8](https://github.com/Erbangurcan/OnlinePetAdoption/pull/8), [#57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57), [#63](https://github.com/Erbangurcan/OnlinePetAdoption/pull/63) |
| SR-08 | `Service.Decide` | [#8](https://github.com/Erbangurcan/OnlinePetAdoption/pull/8), [#57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57) |
| UR-05, SR-09, SR-10, NFR-04 | `Service.Decide`, `Service.IsPlaced` | [#16](https://github.com/Erbangurcan/OnlinePetAdoption/pull/16), [#57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57), [#63](https://github.com/Erbangurcan/OnlinePetAdoption/pull/63) |
| SR-11 | `Service.CloseCompetingApplications` | [#16](https://github.com/Erbangurcan/OnlinePetAdoption/pull/16), [#20](https://github.com/Erbangurcan/OnlinePetAdoption/pull/20) |
| UR-06, SR-12 | `ApplicationHistoryEntry`, `Pages/Application`, `Pages/Staff/Index` | [#7](https://github.com/Erbangurcan/OnlinePetAdoption/pull/7), [#8](https://github.com/Erbangurcan/OnlinePetAdoption/pull/8), [#20](https://github.com/Erbangurcan/OnlinePetAdoption/pull/20), [#63](https://github.com/Erbangurcan/OnlinePetAdoption/pull/63) |
| SR-13 | `Pages/Application`, `Pages/Staff/Index` | [#4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4), [#8](https://github.com/Erbangurcan/OnlinePetAdoption/pull/8), [#61](https://github.com/Erbangurcan/OnlinePetAdoption/pull/61) |
| SR-14 | `Service.CancelPlacement`, `Pages/Staff/Index` | [#63](https://github.com/Erbangurcan/OnlinePetAdoption/pull/63) |
| UR-07, SR-15 | `Service.CloseToApplications`, `Service.ReopenToApplications`, `Pages/Staff/Index` | [#57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57) |
| NFR-01 | `scripts/catalog_performance.py` | [#26](https://github.com/Erbangurcan/OnlinePetAdoption/pull/26) |

Release evidence: [run 116](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/51783790635) built, tested and packaged `aceaf98`, the revision this document describes. The versioned release is planned in K-27, so no release tag is linked yet.

## 13. Open Questions

The answers to Q4–Q9 come from the simulated client session of 22 December 2026. Q10 and Q11 come from the independent review and were answered by the client role on 23 December 2026.

| ID | Question | Answer | Affects |
|---|---|---|---|
| Q4 | How does the shelter grant and revoke staff access? | The system administrator opens and closes accounts. Implemented through configuration | SR-06 |
| Q5 | Does approval immediately finalize placement? | Yes, confirmed (DEC-01) | SR-09 |
| Q6 | What happens to other pending applications after placement? | Closed automatically, confirmed (DEC-02). The reason text was not discussed | SR-11 |
| Q7 | Which events can applicants see, and how is ownership checked? | Status and limited history for anyone who has the link. Staff identities for staff only | UR-03, SR-12 |
| Q8 | Who may suspend or reopen an animal, and what happens to its open cases? | Authorized staff. Open cases are kept, but cannot be approved until the animal is reopened (CR-02, implemented) | SR-01, SR-02, SR-08, SR-15 |
| Q9 | Can the same applicant apply twice for the same animal? | No, only one active application (CR-01, implemented). A rejected application does not block a new one (team assumption) | SR-04 |
| Q10 | What happens if the approved applicant does not come or withdraws? Can staff make the animal available again, and what happens to the closed applications? | Authorized staff can make the animal available again. Applications that were closed stay closed (CR-03, implemented). Follow-up of 25 December: the status is Cancelled, staff choose one of two reasons, the applicant sees the reason without the staff ID, and the same applicant may apply again | SR-09, SR-11, SR-12, SR-14, state model |
| Q11 | Are applicant IDs that differ only in letter case the same applicant? | Yes. For example, A101 and a101 are the same applicant (CR-04, implemented) | SR-04 |

No question is open.

### 13.1 Deferred Items

These points are known and are not part of this version.

| Item | Reason |
|---|---|
| Ownership check on the receipt page (IR-03) | The client role agreed that anyone with the link can open it (Q7) |
| Notifications (IR-05) | Out of scope |
| Reason and history of temporary closures | Not asked for in Q8. The staff page shows who closed the animal and when, until it is reopened |
| More than one running instance | One instance is enough for the shelter in this scope (AD-01, AD-02) |

The client role conditionally accepted the system on 26 December 2026, and both conditions are met. The scenarios, the usability session and the findings are in [AcceptanceEvidence.md](AcceptanceEvidence.md).

Models are in [Models.md](Models.md).

Details, unanswered points and limitations are in the K-13 record.

## 14. AI Assistance

AI assistance was used to compare the K-01 register with the code and tests and to draft the requirement entries. The content was checked against the sources listed in Section 2.2. AI-drafted text does not count as client feedback.

## 15. Change History

### 15.1 Change Requests

| ID | Requester | Reason | Affected requirements | Impact | Decision | Implementation |
|---|---|---|---|---|---|---|
| CR-01 One active application per applicant and animal | Raised by Efe in K-13, agreed in the simulated client role | Duplicates add noise to the staff queue | SR-04, FS-01, decision table | Small, changes an implemented rule, no data format change | Agreed 2026-12-22 | Implemented in K-07, [PR #40](https://github.com/Erbangurcan/OnlinePetAdoption/pull/40) |
| CR-02 Temporarily close an animal to applications | Raised by Efe in K-13, agreed in the simulated client role with open cases kept | Staff cannot stop new applications without a placement | UR-07, SR-01, SR-02, SR-05, SR-07, SR-08, SR-09, SR-10, SR-15, BR-01, BR-06, state model | Medium to high, adds stored closures and data format 5 | Agreed 2026-12-22 | Implemented in K-17, [PR #57](https://github.com/Erbangurcan/OnlinePetAdoption/pull/57) |
| CR-03 Make an animal available again after a no-show or withdrawal | Independent reviewer (IR-04), agreed in the simulated client role | An approved applicant may not come | UR-05, SR-07, SR-09 to SR-12, SR-14, BR-03, BR-07, state model | Medium to high, adds the Cancelled status and data format 6 | Agreed 2026-12-23, follow-up 2026-12-25 | Implemented in K-18, [PR #63](https://github.com/Erbangurcan/OnlinePetAdoption/pull/63) |
| CR-04 Compare applicant IDs without letter case | Independent reviewer (IR-02), agreed in the simulated client role | The same person should not count as two applicants | SR-04, CR-01 | Small, changes the comparison added by CR-01 | Agreed 2026-12-23 | Implemented in K-07, [PR #43](https://github.com/Erbangurcan/OnlinePetAdoption/pull/43) |

The impact is described in the [change analysis](ChangeAnalysis.md). The requirement statements change when each request is implemented.

### 15.2 Versions

| Version | Date | Author | Description | Status |
|---|---|---|---|---|
| 0.1 | 2026-12-17 | Efe Şamil Sarıgül | Initial draft from the brief, kickoff and K-04 tests | Draft |
| 0.2 | 2026-12-18 | Efe Şamil Sarıgül | Aligned with the K-01 register and `main` at `14fb039`: state model, decision table, acceptance tests T1–T6, implementation status | Draft |
| 0.3 | 2026-12-18 | Efe Şamil Sarıgül | Added form-based specifications FS-01 and FS-02 and linked the models | Draft |
| 0.4 | 2026-12-18 | Efe Şamil Sarıgül | Linked each requirement to its scenario and test, updated status after K-06A was merged (`c7f8826`) | Draft |
| 0.5 | 2026-12-22 | Efe Şamil Sarıgül | Added glossary, interfaces and a link to the architecture. Updated evidence for SR-11, SR-12, NFR-01, NFR-03 and T6 to `main` at `2ac1e38`. Clarified in SR-03 that the length is counted after spaces at both ends are removed (question from Ayça in #33) | Draft |
| 0.6 | 2026-12-22 | Efe Şamil Sarıgül | Recorded the simulated client answers to Q4–Q9 and added the change request log with CR-01 and CR-02 | Draft |
| 0.7 | 2026-12-23 | Efe Şamil Sarıgül | Linked the SR-03 tests and the DEF-02 fix from K-16, updated the code baseline to `e660522` | Draft |
| 0.8 | 2026-12-23 | Efe Şamil Sarıgül | Added assumptions and development requirements, corrected the baseline revision and status definitions, noted the missing requirement for an unknown reference | Draft |
| 0.9 | 2026-12-23 | Efe Şamil Sarıgül | Handled the independent review: explained technical terms, added SR-13, Q10 and Q11 and the related assumptions. Updated NFR-03 after K-15 and the CR-01 status | Draft |
| 1.0 | 2026-12-23 | Efe Şamil Sarıgül | First baseline. Marked requirements covered by client decisions as Validated, recorded the answers to Q10 and Q11 and added CR-03 and CR-04 | Baseline |
| 1.1 | 2026-12-23 | Efe Şamil Sarıgül | Added CR-01 after it was merged (`0fa0ca5`): SR-04, BR-05, a decision table row, FS-01 and T7 | Baseline |
| 1.2 | 2026-12-23 | Efe Şamil Sarıgül | Added CR-04 after it was merged (`ec84dcb`): SR-04, BR-05, T7 and Q11. FS-01 now names the duplicate check, as suggested by Anıl on PR #42 | Baseline |
| 1.3 | 2026-12-25 | Efe Şamil Sarıgül | Final update in K-21. Added CR-02 (`8d12fe3`) and CR-03 (`aceaf98`): UR-07, SR-14, SR-15, BR-06, BR-07, FS-03, T8 and T9, with changes to UR-05, SR-01, SR-02, SR-05 and SR-07 to SR-12, the state model and the decision table. Added T10 and T11 from the K-20 audit, the SR-13 test, the links to code and pull requests, and the deferred items | Baseline |
| 1.4 | 2026-12-27 | Efe Şamil Sarıgül | Replaced the deferred item for final acceptance with the result of K-25. No requirement changed | Baseline |
