# K-13 | Validation evidence

- Card: K-13 ([#25](https://github.com/Erbangurcan/OnlinePetAdoption/issues/25)). Owner: Efe.
- Requirements under validation: [Requirements.md](Requirements.md) version 0.4 and [Models.md](Models.md) version 0.2 on `main`.
- Status: **Simulated client decisions recorded on 22 December 2026 (section 4). Independent review is pending.**

## 1. Walkthrough: competing applications and staff approval

Run on a local test instance of `main` with synthetic data. Use synthetic applicant IDs only.

| Step | Action | What the participant should see | Requirements |
|---|---|---|---|
| 1 | Submit two applications for Milo (dog #1): A-101 and A-102. | Two receipts, both Submitted. | SR-02, SR-04 |
| 2 | Without signing in, try to open the staff page. | Redirect to staff sign-in. No case details shown. | SR-06, SR-07 |
| 3 | Sign in as staff and approve A-101. | A-101 Approved. A-102 Closed with the reason "Closed because this animal was adopted." | SR-09, SR-11 |
| 4 | Try to approve A-102. | Refused, nothing changes. | SR-08, SR-10 |
| 5 | Open the catalog. Restart the application and reopen both receipts. | Milo shows Adopted with no application link. Both receipts are unchanged after the restart. | SR-05, SR-10 |
| 6 | Ask: are the receipt texts clear to an applicant? | Record the answer. | UR-03, SR-12 |

## 2. Potential changes to discuss

| ID | Potential change | Why it comes up | Affected requirements | Status |
|---|---|---|---|---|
| CR-01 | Refuse a second Submitted application from the same applicant for the same animal. | Q9: the current code allows duplicates, which adds noise to the staff queue. | SR-04, FS-01, decision table row 5, Q9 | Agreed on 22 December 2026, not implemented |
| CR-02 | Let staff temporarily close an animal to new applications (for example for medical care). Its Submitted applications are kept, and cannot be approved until the animal is reopened. The first proposal was to close them. | Q8: suspension is not supported, so staff cannot stop new applications without a placement. | SR-01, SR-08, BR-01, state model, Q8 | Agreed with this change on 22 December 2026, not implemented |

Only confirmed changes go to K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)) with the affected rule and acceptance criterion.

## 3. Questions for the simulated client

Ask each question before showing the team's current assumption. The IDs refer to [Requirements.md section 13](Requirements.md#13-open-questions). The CR questions include the points raised in the K-07 change analysis ([PR #35](https://github.com/Erbangurcan/OnlinePetAdoption/pull/35)).

| ID | Question |
|---|---|
| Q4 | Who may approve or reject applications, and how should this access be granted and revoked? |
| Q5 | Does an approval place the animal immediately, or is a separate handover confirmation needed? |
| Q6 | What should happen to the other pending applications for the same animal after an approval? |
| Q7 | What should an applicant be able to see about their application? |
| Q9, CR-01 | May the same applicant apply twice for the same animal? If not, is the second one refused, or is the applicant sent to the existing receipt? |
| CR-01 | May an applicant apply again after a rejection? Are IDs that differ only in letter case the same applicant? |
| Q8, CR-02 | May staff close an animal to new applications, for example during medical care? Who may do this and reopen it? |
| CR-02 | Are its open applications closed or kept until the animal returns? What reason should the applicant see? |

## 4. Client session log

| Date | Participant and role | Format | Questions covered | Findings | Decisions | Open items |
|---|---|---|---|---|---|---|
| 2026-12-22 | Erban Gürcan, team member, in the Adoption Coordinator role | Written exchange with AI assistance. Erban evaluated and approved the answers. | Q4–Q9, CR-01, CR-02 | See the decisions below | CR-01 and CR-02 agreed | Listed below |

Efe had the final decisions by 23:37 and the last three answers by 23:58 (message times). The exact time of the session was not recorded.

| ID | Decision |
|---|---|
| Q4 | Only authorized staff approve or reject. The system administrator opens and closes staff accounts. |
| Q5 | Staff approval finalizes the placement. An earlier draft answer, which finalized it at handover, was withdrawn. |
| Q6 | Approval closes the other pending applications for the same animal automatically. |
| Q7 | Anyone who has the unique application link can see the status and limited history. Staff identities are shown to authorized staff only. |
| Q8, CR-02 | Authorized staff can temporarily close an animal to applications. Existing applications are kept, but cannot be approved until the animal is reopened. |
| Q9, CR-01 | The same applicant cannot have more than one active application for the same animal. |
| Confirmed rules | The catalog shows name, species, description and availability (SR-01). An unavailable animal receives no new applications (SR-02). |

Not answered, so the team's assumption stays in use:

- CR-01: whether IDs that differ only in letter case are the same applicant. Assumption: IDs are compared exactly.
- CR-01: applying again after a rejection. An earlier draft answer proposed a 30-day wait, but the final decisions do not include it. Assumption: allowed, because a rejected application is not active.
- CR-02: the text an applicant sees while the animal is closed.

Limitation: the client role was played by a team member who also worked on the requirements, and AI assistance was used. This session is therefore not outside feedback and does not count as the independent review in section 5.

## 5. Independent requirements review

The reviewer must not have written the requirements. Send the named revision and ask for written findings on validity, consistency, completeness, realism, verifiability, comprehensibility and traceability.

| Date | Reviewer role | Revision | Finding | Decision and rationale | Follow-up |
|---|---|---|---|---|---|
| Open | No reviewer available yet | Requirements.md 0.8 | No findings recorded | – | Efe: find a reviewer |

### 5.1 Reviewer search

| Date | Candidate | Result |
|---|---|---|
| 2026-12-23 | Someone outside the team | No reviewer found |
| 2026-12-23 | Ayça, team member who did not write the requirements ([PR #36](https://github.com/Erbangurcan/OnlinePetAdoption/pull/36)) | Not available |

Until a review takes place, every requirement stays Draft and the risk is that a missing or unclear rule is found late.

### 5.2 Internal check by the author

Efe's own check of Requirements.md 0.7 on 23 December 2026, with AI assistance. **It is not the independent review**, because Efe wrote the document.

| ID | Finding | Action |
|---|---|---|
| IC-01 | No assumptions section, although the course brief asks for one. | Added in 0.8 (section 2.8) |
| IC-02 | Review and automated checks were team policy but not written as requirements. | Added in 0.8 (DR-01 to DR-03) |
| IC-03 | The project information named an old code revision. | Corrected in 0.8 |
| IC-04 | The Draft status was defined as "not validated with the client", which no longer fits. | Corrected in 0.8 |
| IC-05 | No system requirement states what an unknown application reference returns. | Open, noted in section 13 of 0.8 |

## 6. Links

- K-03 ([#10](https://github.com/Erbangurcan/OnlinePetAdoption/issues/10)): SRS updates after validation.
- K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)): confirmed changes only.
- [Client scenario](ClientScenario.md) and [decision register](RequirementsDecisions.md) from K-01.
