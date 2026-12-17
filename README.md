# Online Pet Adoption Site

## 1. Project Overview

This project is developed as part of the Software Engineering
Semester Project.

The purpose of the application is to help animal shelters manage
animal records, adoption applications, staff decisions, placement
status and application history.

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

- In Progress: 2
- Review: 1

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
- Application history with decision times, reviewer shown to staff only
- Persistent JSON storage
- Application validation
- Automated unit and integration tests
- Health check endpoint

## 6. Planned Features

- Single placement enforcement
- Deployment and recovery

## 7. Installation

### Prerequisites

- Git
- .NET 10 SDK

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

Approval changes only the application status. Placement and closing
competing applications are not implemented yet.

## 8. Running Tests

```bash
dotnet test tests/OnlinePetAdoption.Tests --configuration Release
```

The project uses xUnit for automated testing.

Testing covers application submission, animal availability,
application retrieval, persistence, staff authorization and
invalid review transitions.

## 9. Data Storage

Applications are stored in the following local JSON file.

`App_Data/applications.json`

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
- Application health check

Changes require successful CI checks and peer review
before integration into the main branch.

## 11. Project Management

- [GitHub Repository](https://github.com/Erbangurcan/OnlinePetAdoption)
- [Kanban Board](https://github.com/users/Erbangurcan/projects/1/views/1)
- [GitHub Actions](https://github.com/Erbangurcan/OnlinePetAdoption/actions)
- [Project Issues](https://github.com/Erbangurcan/OnlinePetAdoption/issues)
- [Project Kickoff and Working Agreement](docs/OnlinePetAdoption_Kickoff.md)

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