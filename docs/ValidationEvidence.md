# K-13 | Validation evidence

- Card: K-13 ([#25](https://github.com/Erbangurcan/OnlinePetAdoption/issues/25)). Owner: Efe.
- Requirements under validation: [Requirements.md](Requirements.md) version 0.4 and [Models.md](Models.md) version 0.2 on `main`.
- Status: **Prepared. Client feedback and independent review are pending.** Nothing below is claimed as feedback until a dated entry is recorded.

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
| CR-01 | Refuse a second Submitted application from the same applicant for the same animal. | Q9: the current code allows duplicates, which adds noise to the staff queue. | SR-04, FS-01, decision table row 5, Q9 | Pending client decision |
| CR-02 | Let staff mark an available animal as unavailable (for example for medical care) and close its Submitted applications with a reason. | Q8: suspension is not supported, so staff cannot stop new applications without a placement. | SR-01, SR-11, state model, Q8 | Pending client decision |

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
| Pending | Not confirmed (Adoption Coordinator role) | – | – | No feedback recorded | – | Q4–Q9, CR-01, CR-02 |

## 5. Independent requirements review

The reviewer must not have written the requirements. Send the named revision and ask for written findings on validity, consistency, completeness, realism, verifiability, comprehensibility and traceability.

| Date | Reviewer role | Revision | Finding | Decision and rationale | Follow-up |
|---|---|---|---|---|---|
| Pending | Not arranged | Requirements.md 0.4 | No findings recorded | – | – |

## 6. Links

- K-03 ([#10](https://github.com/Erbangurcan/OnlinePetAdoption/issues/10)): SRS updates after validation.
- K-07 ([#12](https://github.com/Erbangurcan/OnlinePetAdoption/issues/12)): confirmed changes only.
- [Client scenario](ClientScenario.md) and [decision register](RequirementsDecisions.md) from K-01.
