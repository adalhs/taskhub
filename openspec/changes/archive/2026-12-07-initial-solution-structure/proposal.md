# Proposal

## Why

The repository contains only a README, license, and `.gitignore`. Every future TaskHub capability (authentication, tenancy, projects, boards) needs a backend foundation with clear layering, enforced dependency boundaries, and a reproducible local workflow. Establishing these now, before any feature code exists, keeps later changes small and prevents architectural drift.

## What Changes

- Add a `TaskHub.slnx` solution (the default format of the .NET 10 SDK) at the repository root containing four projects: `src/TaskHub.Api`, `src/TaskHub.Application`, `src/TaskHub.Infrastructure`, and `tests/TaskHub.Tests`, all targeting `net10.0`.
- `TaskHub.Api` is an ASP.NET Core Web API using controllers, stripped of all template sample code (no weather forecast endpoint/model, no sample `.http` content). It composes the application and starts locally with no external services, secrets, or credentials.
- `TaskHub.Application` and `TaskHub.Infrastructure` are empty class libraries with their responsibilities documented; they contain no placeholder abstractions.
- Add `global.json` pinning the .NET 10 SDK with an explicit `rollForward` policy.
- Add xUnit architecture tests (using reflection over project/assembly references, no third-party architecture library) that enforce the dependency rules.
- Update the root `README.md` with overview, planned vs. current capabilities, current vs. intended tech stack, solution structure, dependency rules, prerequisites, and clone/restore/build/run/test instructions.
- Verify the existing `.gitignore` excludes build output and local IDE files (adjust only if gaps are found).

### Out of scope

Central Package Management and lock files, `Directory.Build.props`, analyzers/code-style enforcement, OpenAPI/Scalar, global exception handling/ProblemDetails, health checks, structured logging/OpenTelemetry, authentication/authorization, database and persistence, frontend, Azure/IaC, CI/CD, CodeQL/Dependabot, containerization, API versioning, CORS/rate limiting, and any business features.

## Capabilities

### New Capabilities
- `backend-solution-structure`: Layered solution layout (Api, Application, Infrastructure, Tests), allowed project dependencies, and automated enforcement of those dependency rules.
- `local-development-setup`: Pinned SDK, warning-free reproducible restore/build, API startup with no external dependencies, and accurate developer documentation in the README.

### Modified Capabilities
<!-- None. No specs exist yet. -->

## Impact

- **New code**: solution file, three source projects, one test project, `global.json`, `Program.cs` and `appsettings*.json` / `launchSettings.json` in the Api project.
- **Modified**: `README.md` (and `.gitignore` only if gaps are found).
- **Dependencies**: only those required by the project templates and xUnit (`Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`); no additional NuGet packages.
- **Environment**: contributors need a .NET 10 SDK installed. The current machine only has SDK 11.0.100 (with the 10.0.x runtime), so a .NET 10 SDK must be installed for `global.json` to resolve.
