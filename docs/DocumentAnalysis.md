# K-01 | Document analysis

**Question.** What does the assignment require, what does the current implementation demonstrate and which choices need stakeholder input?

The analysis compares the course brief, kickoff and repository at revision `1920e14`. K-01 identifiers refer to the [candidate register](RequirementsDecisions.md). They are local references for discussion before the K-03 specification.

| Source | Finding | Consequence and open question |
| --- | --- | --- |
| D1 · Software_Engineering_Semester_Project_2026_Fall.docx, Topic 16 | The brief covers animal records, applications, staff review, placement status and history. It requires authorized decisions, defined transitions and at most one finalized placement per animal. | K01-R1 through K01-R6. Q5 and Q6 determine the timing and effect of approval. |
| D2 · Same brief, client and elicitation guidance | A simulated client is acceptable. Direct interaction and independent requirements review need evidence. | Record actual responses and review findings separately. No attendance or acceptance can be inferred from this draft. |
| D3 · [Kickoff](OnlinePetAdoption_Kickoff.md) | UR-01 covers submission, SR-01 covers staff authority and SR-02 covers unique placement. SQLite appears as a candidate. | Preserve these links in K-03. Storage technology remains an engineering choice. |
| D4 · [README](../README.md), [catalog](../src/OnlinePetAdoption.Web/ShelterCatalog.cs) and [service](../src/OnlinePetAdoption.Web/AdoptionApplicationService.cs) | The catalog uses a fixed availability flag. Applications persist in local JSON. The service records Submitted applications and retrieves them by ID. | K01-R1 and K01-R2 have an implementation. K01-R4 needs a shared, durable placement state. A static flag cannot represent a new placement by itself. |
| D5 · [Form handler](../src/OnlinePetAdoption.Web/Pages/Apply.cshtml.cs) and [receipt](../src/OnlinePetAdoption.Web/Pages/Application.cshtml) | The form requires an applicant ID of at most 64 characters. Unknown animals return 404. A valid submission for an unavailable animal returns 409. A receipt can be opened by reference. | K01-R2 has concrete boundaries. Q7 must address ownership and visibility before exposing history under K01-R6. |
| D6 · [Service tests](../tests/OnlinePetAdoption.Tests/AdoptionApplicationServiceTests.cs) and [web tests](../tests/OnlinePetAdoption.Tests/AdoptionWebFlowTests.cs) | Two service tests cover available and unavailable animals. Three web tests cover listing, retrieval after restart and refusal without saving. | Extend coverage to permissions, invalid transitions, competing decisions and persisted history. Existing tests do not establish these properties. |

K-04 evidence links are [issue #3](https://github.com/Erbangurcan/OnlinePetAdoption/issues/3), [pull request #4](https://github.com/Erbangurcan/OnlinePetAdoption/pull/4) and [CI run](https://github.com/Erbangurcan/OnlinePetAdoption/actions/runs/49930324643). These identify implementation evidence only.

## Elicitation status

Document analysis is complete for the sources above. A [direct interview or walkthrough](ClientScenario.md) is pending. Ask the participant to describe current practice before showing proposed answers. Record disagreement, missing information and resulting changes against the relevant rule.

## AI assistance

AI assisted with comparing documents and code, drafting scenarios and identifying conflicting outcomes. The analysis distinguishes the kickoff's proposed SQLite storage from K-04's actual JSON storage. Human verification of the draft and recording of any corrections remain pending. AI-generated answers do not count as stakeholder feedback.
