# Online Pet Adoption Site

## 1. Project Overview

This project is developed as part of the Software Engineering
Semester Project.

The purpose of the application is to help animal shelters manage
animal records, adoption applications, staff decisions, placement
status and application history.

Progress report: [23 December 2026 checkpoint (PDF)](docs/OnlinePetAdoptionProgressReportFormatted.pdf)


## 2. Team Members

- Erban Gürcan
- Efe Şamil Sarıgül
- Anıl Güler
- Ayça Keskin

## 3. Development Methodology

The team follows the Kanban methodology.

### Workflow

Backlog → Ready → In Progress → Review → Done

### Work in Progress Limits

- In Progress: 4 (one card per team member)
- Review: 2

The initial limits were In Progress 2 and Review 1. They were raised during
the project. The policy record is in the
[Project Kickoff](docs/OnlinePetAdoption_Kickoff.md) and the measured flow in
[Kanban Flow Metrics](docs/KanbanMetrics.md).

### Development Practices

- Test-Driven Development (TDD)
- Continuous Integration (CI)
- Peer Code Review
- Version Control with Git and GitHub
- Continuous Process Improvement

## 4. Technologies

- C#
- ASP.NET Core
- .NET 10
- Razor Pages
- xUnit
- GitHub Actions
- GitHub Projects

## 5. Current Features

- Animal listing
- Animal availability information
- Adoption application submission
- Application status retrieval
- Authorized staff review (approve or reject)
- Single placement per animal: approval closes competing applications with a reason
- Placement cancellation with a reason, which makes the animal available again
- Temporary closing and reopening of an animal by staff
- Application history with decision times, reviewer shown to staff only
- Persistent JSON storage
- Application validation
- Automated unit and integration tests
- Health check endpoint
- Versioned Docker package, test deployment and rollback rehearsal in CI

## 6. Planned Features

- None. The agreed changes CR-01 to CR-04 are implemented. Deferred items are
  in [Requirements.md](docs/Requirements.md), section 13.1.

## 7. Installation

### Prerequisites

- Git
- .NET 10 SDK
- Docker, only to run the packaged release (see
  [Deployment and Rollback](docs/DeploymentAndRollback.md))

To run the released package instead of the source, follow
[Release v1.0.0](docs/Release.md), section 5. It covers downloading and
checking the package, configuration, health, logs, backup, rollback, restore
and reset.

The commands below also work unchanged in Windows PowerShell.

On Windows, clone into a short folder path such as `C:\src`. A deeply nested
folder can make `git clone` fail with `Filename too long`.

### Clone the repository

```bash
git clone https://github.com/Erbangurcan/OnlinePetAdoption.git
cd OnlinePetAdoption
```

### Build the application

```bash
dotnet build src/OnlinePetAdoption.Web
```

### Run the application

```bash
dotnet run --project src/OnlinePetAdoption.Web --no-launch-profile --urls http://127.0.0.1:5087
```

Open the application in a browser.

http://127.0.0.1:5087

Stop the application with Ctrl + C in the same window.

### Health Check

http://127.0.0.1:5087/health

Expected response: Healthy

### Staff review

Staff accounts come from configuration. No account exists by default,
so nobody can review applications until one is set. Set a demo access code
of your own in PowerShell before running the application.

```powershell
$env:Staff__Accounts__staff001 = "choose-a-demo-code"
```

In Bash, use `export Staff__Accounts__staff001="choose-a-demo-code"`.

Open http://127.0.0.1:5087/staff and sign in as staff001.
Never commit access codes to the repository.

Approving an application finalizes the placement: the animal is shown as
Adopted and other submitted applications for it are closed with a reason.
If the applicant withdraws or does not come, staff can cancel the placement.
Staff can also close an animal to applications temporarily and reopen it.

## 8. Running Tests

```bash
dotnet test tests/OnlinePetAdoption.Tests --configuration Release
```

The project uses xUnit for automated testing.

Testing covers application submission, animal availability,
application retrieval, persistence, staff authorization,
invalid review transitions, single placement and application history.

## 9. Data Storage

Applications are stored in a local JSON file. With the run command above it
is created in the project folder:

`src/OnlinePetAdoption.Web/App_Data/applications.json`

Temporarily closed animals are stored next to it in
`applications.closures.json`.

The storage location can be configured through the
Adoptions__StoragePath environment variable.

Only synthetic data should be used during development and testing.

Example applicant identifier: applicant-001

## 10. Continuous Integration

GitHub Actions automatically performs the following checks
for pull requests targeting main and pushes to main.

- Application build
- Package restoration
- Automated xUnit tests
- Test summary and result file, also when tests fail
- Application health check
- Versioned Docker image, test deployment and package upload
- Rollback rehearsal with the previous compatible package

Changes require successful CI checks and peer review
before integration into the main branch.

## 11. Project Management

- [GitHub Repository](https://github.com/Erbangurcan/OnlinePetAdoption)
- [Kanban Board](https://github.com/users/Erbangurcan/projects/1/views/1)
- [GitHub Actions](https://github.com/Erbangurcan/OnlinePetAdoption/actions)
- [Project Issues](https://github.com/Erbangurcan/OnlinePetAdoption/issues)
- [Project Kickoff and Working Agreement](docs/OnlinePetAdoption_Kickoff.md)
- [Final Acceptance and Usability](docs/AcceptanceEvidence.md)
- [Independent Setup Record](docs/IndependentSetup.md)
- [CI Test Reporting and Failure Analysis](docs/PipelineReport.md)
- [Controlled Fault Injection](docs/FaultInjection.md)
- [Release v1.0.0](docs/Release.md)
- [Deployment and Rollback](docs/DeploymentAndRollback.md)

## 12. Project Scope

The initial system focuses on animal adoption management.

The following features are outside the current scope.

- Real payment processing
- External identity verification
- Automated applicant evaluation

## 13. AI Assistance

AI assistance has been used during project planning,
documentation, test design and implementation.

The team is responsible for reviewing, understanding,
testing and verifying the adopted outputs.
