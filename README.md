# cicd-lab

Sample ASP.NET Core MVC app used to practice a CR -> work item -> PR -> CI -> approval flow
with GitHub and Azure DevOps. It contains no business data.

## Layout

| Path | Description |
|---|---|
| `src/CicdLab.Web` | MVC app. `/health` for health checks, `/cr?text=...` extracts a CR number |
| `tests/CicdLab.Tests` | xUnit unit and functional tests |
| `azure-pipelines.yml` | Azure Pipelines CI (build, test, coverage, publish artifact) |

## Local build

```
dotnet test
```

The SDK version is pinned in `global.json` (9.0.x).

## Branch and commit convention (lab)

- Branch: `feature/CR-<number>-<short-description>`
- Commit / PR title: include the CR number, e.g. `CR-90001 add README`
- CR numbers used here are fake lab values.
