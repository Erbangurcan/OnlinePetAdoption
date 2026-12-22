# Architecture

- Work item: K-03
- Version: 0.1 (Draft)
- Related: [Requirements](Requirements.md), [Models](Models.md)
- Code baseline: `main` at `2ac1e38`

## 1. Overview

One ASP.NET Core application serves the pages, applies the rules and stores the data.

```mermaid
flowchart LR
    user(["Applicant or staff"]) --> pages["Razor Pages"]
    pages --> catalog["ShelterCatalog"]
    pages --> accounts["StaffAccounts"]
    pages --> service["AdoptionApplicationService"]
    service --> store[("JSON file")]
    operator(["Operator or CI"]) --> health["/health"]
```

## 2. Responsibilities and Interfaces

| Component | Responsibility | Interface |
|---|---|---|
| Razor Pages | Input validation, staff-only access, messages and HTTP status codes | Routes in [Requirements 2.6](Requirements.md) |
| `ShelterCatalog` | Fixed synthetic animal records | `Animals`, `Find(id)` |
| `StaffAccounts` | Checks staff credentials from configuration | `IsValid(staffId, accessCode)` |
| `AdoptionApplicationService` | Business rules, state transitions, single placement, history and saving | `Submit`, `Approve`, `Reject`, `IsPlaced`, `Find`, `GetAll`, `GetForAnimal` |
| JSON file | Keeps applications and their history across restarts | Read at startup, rewritten on each change |

## 3. Decisions and Trade-offs

| ID | Decision | Reason | Cost | Requirements |
|---|---|---|---|---|
| AD-01 | Store data in one JSON file instead of the SQLite option in the kickoff | Small synthetic data set, no database to install or migrate | The whole file is rewritten on each change, and only one application instance may use it | SR-05, NFR-03 |
| AD-02 | Check and save each decision inside one lock | Two staff members cannot place the same animal, and approval and closures are saved together | Changes wait for each other. The lock works within one process only | SR-10, SR-11, NFR-04 |
| AD-03 | Derive the placement from the Approved application instead of storing a second record | The placement and the application cannot disagree | A placement cannot hold its own data, such as a handover date, without a change | SR-09, SR-10 |
| AD-04 | Check staff authority in the pages and again in the service | A new page cannot bypass the rule by mistake | The check exists in two places | SR-07, NFR-02 |

For AD-01, a save writes a temporary file first and then replaces the old one, so a failed write leaves the previous data in place. Move to a database if the shelter needs more than one running instance.

## 4. Tool Integration

| Tool | Purpose | Connects to |
|---|---|---|
| GitHub Projects and Issues | Backlog, owners and card status | Pull requests refer to the issue and card ID |
| Git and GitHub | Versioned code and documents, peer review | A pull request to `main` starts GitHub Actions |
| .NET CLI and xUnit | Build and automated tests | Run locally and in GitHub Actions |
| GitHub Actions | Build, test, smoke test, package and rollback rehearsal ([workflow](../.github/workflows/)) | Result is shown on the pull request. A failed step stops the later ones |
| Docker | Versioned image labelled with the commit | Built, started and checked in GitHub Actions, saved as a run artifact |
