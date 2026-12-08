# local-development-setup Specification

## Purpose

Ensures any developer can reproducibly restore, build, run, and test the TaskHub backend locally, with documentation that matches the current implementation.

## Requirements

### Requirement: SDK version is pinned
The repository SHALL pin the .NET SDK with a `global.json` at the repository root that specifies a .NET 10 SDK version and an explicit roll-forward policy.

#### Scenario: Matching SDK installed
- **WHEN** a developer with a .NET 10 SDK at or above the pinned version (within the roll-forward policy) runs any `dotnet` command in the repository
- **THEN** the command uses a .NET 10 SDK

#### Scenario: No compatible SDK installed
- **WHEN** a developer without a compatible .NET 10 SDK runs `dotnet build`
- **THEN** the SDK reports that the required version cannot be found instead of silently using another major version

### Requirement: Clean clone restores and builds without warnings
A clean clone of the repository SHALL restore and build successfully with the required SDK and produce zero build warnings.

#### Scenario: Clean build
- **WHEN** `dotnet restore` and `dotnet build` are run on a fresh clone
- **THEN** both succeed and the build reports 0 warnings and 0 errors

### Requirement: API starts without external dependencies
The API SHALL start locally without requiring external services, secrets, or credentials, and SHALL NOT include template sample endpoints.

#### Scenario: Local startup
- **WHEN** a developer runs the API project with default settings on a machine with no database, cloud account, or environment secrets configured
- **THEN** the application starts and listens for HTTP requests

#### Scenario: Template sample endpoint removed
- **WHEN** a client requests the template's sample weather forecast route
- **THEN** the API responds with 404 Not Found

### Requirement: Build artifacts and local IDE files are not tracked
The repository's ignore rules SHALL exclude generated build output and local IDE files.

#### Scenario: Build then check status
- **WHEN** the solution is built and `git status` is run
- **THEN** no `bin/`, `obj/`, or `.vs/` content appears as untracked

### Requirement: README documents the project accurately
The root `README.md` SHALL describe the project overview and purpose, planned capabilities, current versus intended technology stack, solution structure and project responsibilities, dependency rules, prerequisites including the required .NET SDK version, and clone, restore, build, run, and test instructions. It MUST NOT present planned features as implemented.

#### Scenario: Following the README
- **WHEN** a developer follows the README's instructions on a machine with the prerequisites
- **THEN** they can clone, restore, build, run, and test the application locally without additional undocumented steps

#### Scenario: Stack is clearly split
- **WHEN** a reader looks at the technology stack section
- **THEN** technologies in use today (ASP.NET Core, C#, xUnit) are listed separately from intended ones (React, TypeScript, EF Core, SQL Server, Azure, GitHub Actions)

#### Scenario: Planned features
- **WHEN** a reader looks at the capabilities section
- **THEN** authentication, SSO, authorization, tenancy, projects, boards, notifications, and audit logging are labelled as planned, not implemented
