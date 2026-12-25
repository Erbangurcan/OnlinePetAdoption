# Architecture

- Work items: K-03, K-21
- Version: 1.0
- Related: [Requirements](Requirements.md), [Models](Models.md)
- Code baseline: `main` at `aceaf98`

## 1. Overview

One ASP.NET Core application serves the pages, applies the rules and stores the data.

```mermaid
flowchart LR
    user(["Applicant or staff"]) --> pages["Razor Pages"]
    pages --> catalog["ShelterCatalog"]
    pages --> accounts["StaffAccounts"]
    pages --> service["AdoptionApplicationService"]
    service --> store[("applications.json")]
    service --> closures[("applications.closures.json")]
    operator(["Operator or CI"]) --> health["/health"]
```

## 2. Responsibilities and Interfaces

| Component | Responsibility | Interface |
|---|---|---|
| Razor Pages | Input validation, staff-only access, messages and HTTP status codes | Routes in [Requirements 2.6](Requirements.md) |
| `ShelterCatalog` | Fixed synthetic animal records | `Animals`, `Find(id)` |
| `StaffAccounts` | Checks staff credentials from configuration | `IsValid(staffId, accessCode)` |
| `AdoptionApplicationService` | Business rules, state transitions, single active placement, temporary closures, history and saving | `Submit`, `Approve`, `Reject`, `CancelPlacement`, `CloseToApplications`, `ReopenToApplications`, `IsPlaced`, `IsClosedToApplications`, `FindClosure`, `Find`, `GetAll`, `GetForAnimal` |
| `applications.json` | Keeps applications and their history across restarts | Read at startup, rewritten on each change |
| `applications.closures.json` | Keeps the animals that are temporarily closed | Read at startup, rewritten on each change. A missing file means that no animal is closed |

## 3. Decisions and Trade-offs

| ID | Decision | Reason | Cost | Requirements |
|---|---|---|---|---|
| AD-01 | Store data in JSON files instead of the SQLite option in the kickoff | Small synthetic data set, no database to install or migrate | A whole file is rewritten on each change, and only one application instance may use it | SR-05, NFR-03 |
| AD-02 | Check and save each decision, cancellation and animal closure inside one lock | Two staff members cannot place the same animal, and an animal cannot be closed and placed at the same time | Changes wait for each other. The lock works within one process only | SR-10, SR-11, SR-14, SR-15, NFR-04 |
| AD-03 | Derive the placement from the Approved application instead of storing a second record | The placement and the application cannot disagree | A placement cannot hold its own data, such as a handover date, without a change | SR-09, SR-10 |
| AD-04 | Check staff authority in the pages and again in the service | A new page cannot bypass the rule by mistake | The check exists in two places | SR-07, NFR-02 |
| AD-05 | Keep temporary closures in their own file instead of adding them to the applications (CR-02) | The stored applications do not change, and older data loads without a migration | Two files belong together in a backup. Reopening removes the record, so there is no closure history | SR-05, SR-15 |
| AD-06 | Store a cancelled placement as a new application status instead of a separate record (CR-03) | It follows AD-03: the animal is free as soon as no application is Approved, and the history keeps the reason | Older releases cannot show the status, so the data format rises to 6 and rollback to them needs a backup ([rollback](DeploymentAndRollback.md)) | SR-10, SR-12, SR-14 |

For AD-01, a save writes a temporary file first and then replaces the old one, so a failed write leaves the previous data in place. Move to a database if the shelter needs more than one running instance.

## 4. Tool Integration

| Tool | Purpose | Connects to |
|---|---|---|
| GitHub Projects and Issues | Backlog, owners and card status | Pull requests refer to the issue and card ID |
| Git and GitHub | Versioned code and documents, peer review | A pull request to `main` starts GitHub Actions |
| .NET CLI and xUnit | Build and automated tests | Run locally and in GitHub Actions |
| GitHub Actions | Build, test, smoke test, package and rollback rehearsal ([workflow](../.github/workflows/)) | Result is shown on the pull request. A failed step stops the later ones |
| Docker | Versioned image labelled with the commit | Built, started and checked in GitHub Actions, saved as a run artifact |
