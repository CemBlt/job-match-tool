# Job Match Tool

Job Match Tool collects requirements and salary data from junior .NET job listings (and developer salary surveys, defaulting to the last 12 months) and compares them with a developer's profile. It shows which requirements the developer already meets, which skills are missing, and what salary range is realistic for that profile. The project is built with C#, ASP.NET Core Web API and Entity Framework Core, and it grows step by step to cover what junior backend roles ask for: REST APIs, SQL, JWT authentication, xUnit tests, Docker, deployment and a pull request based Git workflow.

## How to run

Requirements: .NET 11 SDK

```
git clone https://github.com/cemblt/job-match-tool.git
cd job-match-tool
dotnet run --project src/JobMatch.Api
```

The API runs at `http://localhost:5203`.

To try the endpoints, open `src/JobMatch.Api/JobMatch.Api.http` in Visual Studio and send the requests from top to bottom. Data is kept in memory, so the list is empty each time the app starts.