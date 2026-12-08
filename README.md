# TaskHub

A multi-tenant project management SaaS, being built incrementally with ASP.NET Core, React, SQL Server, and Azure.

> **Status:** early development. Only the backend solution structure exists today. None of the planned application capabilities listed below are implemented yet.

## Project overview

TaskHub is a cloud-based, multi-tenant project management SaaS application that will allow users to organize projects, create and manage work items, collaborate with team members, and track progress through Kanban boards.

The project is primarily intended for professional development, with an emphasis on modern software architecture, security, automated testing, cloud infrastructure, and DevOps best practices.

Development will be incremental, with each change introducing a focused set of capabilities.

## Planned capabilities

None of the following are implemented yet:

- User registration and authentication
- Single sign-on (SSO)
- Role-based authorization
- Organization and tenant management
- Project and work item management
- Kanban boards
- Team collaboration
- Notifications
- Audit logging

## Technology stack

### Current

- C# on .NET 10 (`net10.0`)
- ASP.NET Core Web API (controllers)
- xUnit for automated tests

### Intended (not yet in use)

- React with TypeScript
- Entity Framework Core
- SQL Server
- Microsoft Azure
- GitHub Actions for CI/CD

## Solution structure

```text
TaskHub.slnx
global.json
src/
  TaskHub.Api/             HTTP endpoints, middleware, configuration, dependency injection composition
  TaskHub.Application/     Use cases, business logic, and abstractions
  TaskHub.Infrastructure/  Implementations of application abstractions and external integrations
tests/
  TaskHub.Tests/           Automated tests, including architecture tests
```

The API currently exposes no endpoints, and the Application and Infrastructure projects contain no code yet.

## Architectural dependency rules

- `TaskHub.Api` may reference `TaskHub.Application` and `TaskHub.Infrastructure`.
- `TaskHub.Infrastructure` may reference `TaskHub.Application`.
- `TaskHub.Application` must not reference any other solution project.
- Production projects must not reference `TaskHub.Tests`.

These rules are enforced by xUnit architecture tests in `tests/TaskHub.Tests/Architecture`, which check both direct and transitive references.

## Development prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (10.0.100 or a later 10.0.x SDK). `global.json` pins the SDK to .NET 10 and does not allow roll-forward to a newer major version, so builds fail if only a different major SDK is installed.
- Git

No database, cloud account, secrets, or other external services are required.

## Getting started

```powershell
# Clone
git clone https://github.com/adalhs/taskhub.git
cd taskhub

# Restore and build
dotnet restore
dotnet build --no-restore

# Run the API (listens on http://localhost:5110)
dotnet run --project src/TaskHub.Api

# Run the tests
dotnet test
```

The API has no endpoints yet, so requests to any route currently return `404 Not Found`.