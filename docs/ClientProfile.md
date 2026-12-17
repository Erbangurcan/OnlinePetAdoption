# K-01 | Simulated client profile

**Happy Paws Animal Shelter** is a fictional shelter for the Online Pet Adoption Site, Topic 16. The proposed client representative is the Adoption Coordinator. A participant has yet to confirm this role. This draft records a working scenario for requirements analysis.

## Operating context

Assume one small shelter with several staff members who may review applications at the same time. Applicants browse animals remotely. A foster caregiver may need placement updates without using the site. Use synthetic applicant identifiers throughout demonstrations.

The coordinator wants staff to answer three questions reliably. Which animals are open for applications? Who made each decision? Can two staff members accidentally place the same animal twice?

| Goal | Observable outcome |
| --- | --- |
| Keep listings useful | Applicants can distinguish open and unavailable animals before filling in a form. |
| Preserve applications | A successful submission produces a reference that still resolves after a restart. |
| Keep decisions accountable | Staff can trace a decision to its actor, time and application. |
| Avoid conflicting commitments | Two overlapping approvals produce at most one finalized placement for the animal. |

## Scope and authority

The project covers animal records, adoption applications, staff review, placement status and application history. Staff make adoption decisions. Automated applicant scoring, external identity verification and payments are outside this release.

The coordinator would resolve shelter policy questions within the course constraints. The team proposes immediate placement on approval. The handling of other applicants and access to history remain open for validation.

## Contact plan

Erban Gürcan coordinates K-01. Arrange a short interview or prototype walkthrough with an agreed participant by call or written exchange. Request feedback approximately weekly when available. Record dates, participants, findings and decisions in the [session log](ClientScenario.md#session-log). Keep unanswered questions open and label any temporary assumption.

Arrange a separate independent requirements review with an instructor, another team or an agreed role-player who did not author the requirements. No session or review is claimed here.

## Working documents

- [Stakeholder roles and conflicts](StakeholderAnalysis.md)
- [Document findings and evidence](DocumentAnalysis.md)
- [Interview guide and walkthroughs](ClientScenario.md)
- [Candidate rules and validation plan](RequirementsDecisions.md)
