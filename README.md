# Online Pet Adoption Site

Kickoff for the Software Engineering semester project. Team members are Erban Gürcan, Efe Şamil Sarıgül, Anıl Güler, and Ayça Keskin. The team is using Kanban and will validate the rules with a simulated shelter adoption coordinator.

## Local setup

Install the .NET 10 SDK, then run the commands from this directory.

```sh
dotnet build src/OnlinePetAdoption.Web
dotnet run --project src/OnlinePetAdoption.Web --no-launch-profile --urls http://127.0.0.1:5087
```

Open http://127.0.0.1:5087/health. A successful response is HTTP 200 with the body Healthy.

## Current scope

This baseline contains the ASP.NET Core host, its health endpoint, a build and health smoke check for GitHub Actions, and the [kickoff proposal](docs/OnlinePetAdoption_Kickoff.md). The proposal includes the draft Kanban policies, starter backlog, and elicitation questions. Product behavior will be added through reviewed work items. Introduce the documented xUnit checks as soon as package restore is available. Preserve Red and Green history for the first business rule.

The team still needs a shared repository and board, a named client role-player, and an independent reviewer. Keep the board and CI run links with the work items. Record which parts of this AI-assisted kickoff the team adopts and verifies.
