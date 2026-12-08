# backend-solution-structure Specification

## Purpose

Defines the layered layout of the TaskHub backend solution and the project dependency rules that keep the layers independent and testable.

## Requirements

### Requirement: Solution contains the four defined projects
The repository SHALL contain a solution at its root that includes exactly these projects, each targeting `net10.0`: `src/TaskHub.Api`, `src/TaskHub.Application`, `src/TaskHub.Infrastructure`, and `tests/TaskHub.Tests`.

#### Scenario: All projects are present and in the solution
- **WHEN** the solution's project list is inspected
- **THEN** it lists all four projects at their specified directories

#### Scenario: A project is missing from the solution
- **WHEN** one of the four projects exists on disk but is not part of the solution
- **THEN** the change does not meet its acceptance criteria

### Requirement: Api project is a controller-based web API
`TaskHub.Api` SHALL be an ASP.NET Core Web API that uses controllers and is responsible for HTTP endpoints, middleware, application configuration, and dependency injection composition.

#### Scenario: Api uses controllers
- **WHEN** the Api project's startup is inspected
- **THEN** controllers are registered and mapped, and no minimal-API endpoints are defined

### Requirement: Application and Infrastructure projects contain no template or placeholder code
`TaskHub.Application` and `TaskHub.Infrastructure` SHALL be class libraries that contain no template-generated sample classes and no speculative abstractions.

#### Scenario: Libraries are empty of sample code
- **WHEN** the source files of the Application and Infrastructure projects are listed
- **THEN** no template-generated `Class1` or equivalent placeholder types exist

### Requirement: Allowed project references
Project references SHALL follow these rules: Api MAY reference Application and Infrastructure; Infrastructure MAY reference Application; Application MUST NOT reference any other solution project; no production project MAY reference the Tests project.

#### Scenario: Compliant references
- **WHEN** the project references of all solution projects are evaluated
- **THEN** every reference is permitted by the dependency rules

#### Scenario: Application references another solution project
- **WHEN** `TaskHub.Application` references `TaskHub.Infrastructure` or `TaskHub.Api`
- **THEN** the architecture tests fail

#### Scenario: Infrastructure references Api
- **WHEN** `TaskHub.Infrastructure` references `TaskHub.Api`
- **THEN** the architecture tests fail

#### Scenario: Production project references Tests
- **WHEN** any of Api, Application, or Infrastructure references `TaskHub.Tests`
- **THEN** the architecture tests fail

### Requirement: Dependency rules are enforced by automated tests
The dependency rules SHALL be verified by xUnit architecture tests in `TaskHub.Tests` that run as part of the standard test command and that evaluate both direct and transitive assembly dependencies.

#### Scenario: Architecture tests pass on a compliant solution
- **WHEN** the test suite is run on the solution as delivered
- **THEN** all architecture tests pass

#### Scenario: Transitive violation is detected
- **WHEN** a production project would reach a forbidden project only through an intermediate project
- **THEN** the architecture tests fail
