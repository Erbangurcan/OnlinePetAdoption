# K-25 | Final acceptance and usability

- Card: [K-25, issue #53](https://github.com/Erbangurcan/OnlinePetAdoption/issues/53). Owner: Efe Şamil Sarıgül
- Criteria: walkthroughs A to E in [ClientScenario.md](ClientScenario.md) and the acceptance tests in [Requirements.md](Requirements.md), section 11
- Status: **In progress.** The acceptance scenarios passed. The participant session and the acceptance decision are still open.

| Part | Status |
|---|---|
| 1. Acceptance scenarios | Done, 25 of 25 steps passed |
| 2. Participant session | Pending, no session has taken place |
| 3. Findings | Pending |
| 4. Acceptance decision | Pending |

## 1. Acceptance scenarios

- Date: 25 December 2026
- Source revision: `main` at `aceaf98`, Release build
- Data: synthetic applicant IDs and two demo staff accounts. Scenarios A, B and D started with an empty data folder. C continued after B, and E continued after D.
- Method: a script sent the requests to the running application and read the pages and the stored data. "Restart" means that the process was stopped and started again. No person took part, so this section says nothing about usability.

### A. Submit and return

Requirements: SR-02 to SR-05, SR-13, T7, T10, T11

| Step | Expected | Actual | Status |
|---|---|---|---|
| Submit A-101 for Milo | Redirect to a receipt, one application stored | HTTP 302, 1 stored | Pass |
| Restart, reopen the receipt | Milo, Submitted. Milo still available | Receipt: Submitted. Catalog: Available | Pass |
| Submit a blank ID | Message, nothing stored | "Enter an applicant ID.", 1 stored | Pass |
| Submit an ID of 65 characters | Message, nothing stored | "Use at most 64 characters.", 1 stored | Pass |
| Submit an ID of 64 characters with spaces around it | Accepted | HTTP 302, 2 stored | Pass |
| Submit a-101 for Milo again | Refused as a duplicate, letter case ignored | HTTP 409, 2 stored | Pass |
| Open an unknown reference | 404 | HTTP 404 | Pass |

### B. An unavailable animal

Requirements: SR-01, SR-02

| Step | Expected | Actual | Status |
|---|---|---|---|
| Look for an application link for Luna | Unavailable, no link | Unavailable, link: no | Pass |
| Submit directly for Luna | 409, nothing stored | HTTP 409, 0 stored | Pass |
| Submit directly for an unknown animal | 404, nothing stored | HTTP 404, 0 stored | Pass |

### C. Competing staff decisions

Requirements: SR-06 to SR-12, T1 to T5

| Step | Expected | Actual | Status |
|---|---|---|---|
| Approve A without signing in | Sent to sign-in, both stay Submitted | HTTP 302 to sign-in, both Submitted: yes | Pass |
| Sign in with a wrong access code | Refused | HTTP 200, still on sign-in | Pass |
| Two staff members approve A and B at the same time | One succeeds, the other is refused. Hazel Adopted | HTTP 302 and 409. Stored: Approved, Closed. Hazel: Adopted | Pass |
| Repeat the losing approval | 409, no second placement | HTTP 409 | Pass |
| Open the closed receipt | Closed with the reason, no staff ID | Closed, "Closed because this animal was adopted.", staff ID shown: no | Pass |
| Reject one of two applications for Milo | Only this one changes, Milo stays available | Rejected and Submitted. Milo: Available | Pass |

### D. Temporary closure

Requirements: SR-15, T8

| Step | Expected | Actual | Status |
|---|---|---|---|
| Close Milo to applications | Catalog shows Temporarily closed, no link | HTTP 302. Temporarily closed, link: no | Pass |
| Submit a third application | 409, nothing stored | HTTP 409, 2 stored | Pass |
| Restart, then approve A | 409, A and B stay Submitted | HTTP 409. Submitted, Submitted | Pass |
| Reopen Milo and approve A | A Approved, B Closed | HTTP 302 and 302. Approved, Closed | Pass |

### E. Cancelled placement

Requirements: SR-12, SR-14, T9

| Step | Expected | Actual | Status |
|---|---|---|---|
| Cancel the placement without a reason | 400, nothing changes | HTTP 400, Approved | Pass |
| Cancel it with the reason "The applicant did not come" | A Cancelled, B stays Closed, Milo Available | HTTP 302. Cancelled, Closed. Milo: Available | Pass |
| Open the receipt of A | Cancelled with the reason, no staff ID | Cancelled, reason shown: yes, staff ID shown: no | Pass |
| Cancel it again | 409, nothing changes | HTTP 409, Cancelled | Pass |
| Restart. The same applicant applies again and is approved | New application accepted and Approved, Milo Adopted | HTTP 302 and 302. Approved. Milo: Adopted | Pass |

## 2. Participant session

**Pending.** This section is filled in only after a real session.

Give the participant the task, not the solution. Do not help unless the participant is stuck, and write that down. Use synthetic applicant IDs only.

| ID | Role | Task | What to observe |
|---|---|---|---|
| U1 | Applicant | Find an animal that you can adopt and apply for it. | Finds the form without help |
| U2 | Applicant | Close the page. Later, find out what happened to your application. | Notices that the page address must be kept |
| U3 | Applicant | Try to apply for Luna. | Understands why it is not possible |
| U4 | Staff | Sign in and approve one of two applications for the same animal. | Expects that the other one is closed |
| U5 | Staff | An animal is ill. Stop new applications for a while, then allow them again. | Finds the close and reopen buttons |
| U6 | Staff | The adopter did not come. Make the animal available again. | Finds the cancellation and chooses the right reason |

Record for each task: done without help, done with help, or not done, and what the participant said.

| Date | Participant and role | Format | Task | Result | Observation |
|---|---|---|---|---|---|
| Pending | | | U1 to U6 | | |

Questions after the tasks:

1. Which text or button was unclear?
2. Did the application receipt tell you what you needed to know?
3. What would stop you from using this site?

## 3. Findings

| ID | Finding | Requirement | Decision (fix, defer or no change) | Link |
|---|---|---|---|---|
| Pending | | | | |

Known limits before the session: anyone with the link can open a receipt (Q7), and there are no notifications. Both are listed in the requirements.

## 4. Acceptance decision

**Pending.** The simulated client role decides after section 2 and 3 are complete.

| Date | Role and name | Decision | Conditions |
|---|---|---|---|
| Pending | | | |
