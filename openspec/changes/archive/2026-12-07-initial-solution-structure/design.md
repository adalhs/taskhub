# Design

## Context

The repository currently holds only `README.md`, `LICENSE`, `.gitignore`, and the `openspec/` folder (see proposal.md for motivation and scope). The development machine has the .NET 11.0.100 SDK installed, together with 8, 9, 10 (10.0.15), and 11 runtimes, but **no .NET 10 SDK**. Project constraints favor simplicity, maintainability, and testability, and discourage unrequired dependencies and abstractions.

## Goals / Non-Goals

**Goals:**
- A four-project layered solution that builds warning-free and starts locally with nothing external.
- Dependency rules that fail the test suite when violated, including transitively.
- A README that a new contributor can follow end to end.

**Non-Goals:**
- Any shared build configuration, package management policy, or analyzers (explicitly deferred).
- Placeholder interfaces, DI extension methods, or sample controllers "to show the pattern".

## Decisions

### 1. Scaffold with the official `dotnet new` templates, then prune
Use `dotnet new sln`, `webapi --use-controllers --no-openapi`, `classlib`, and `xunit`, then delete template sample code (`WeatherForecast` model/controller, `Class1.cs`, `UnitTest1.cs`, sample `.http` file, the OpenAPI package reference if present). Templates give standard, current project settings (`net10.0`, `Nullable`, `ImplicitUsings`) with the least hand-written XML.
*Alternative:* hand-write csproj files. Rejected: more error-prone, no benefit.

### 2. Solution file format: `.slnx`
`dotnet new sln` on the .NET 10 SDK produces `TaskHub.slnx`, which is the default format and is supported by Visual Studio 2022 17.14+ and Visual Studio 2026. 
*Alternative:* classic `.sln` (`--format sln`). Only needed if tooling compatibility problems appear.

### 3. `global.json`: pin 10.0.100 with `rollForward: latestFeature`, `allowPrerelease: false`
Pinning the 10.0.100 baseline with `latestFeature` allows newer 10.0.x feature bands and patches, while refusing other major versions (e.g. SDK 11), so builds match the required `net10.0` toolchain. Roll-forward is explicit as required.
*Alternatives:* `latestMajor` (would accept SDK 11, defeating the pin); `disable` (needs an exact patch on every machine, high friction); `latestPatch` (blocks newer feature bands needlessly).

### 4. Architecture tests parse `.csproj` files and also inspect assembly references
- **Project-reference test (authoritative):** locate the repository root by walking up from the test assembly directory until `global.json` is found, load each project's `<ProjectReference>` items with `System.Xml.Linq`, build the graph, and assert the allowed-reference rules using the transitive closure. Declared references are checked, so unused references (which the compiler elides from assemblies) are still caught.
- **Assembly-reference test (complement):** use `Assembly.GetReferencedAssemblies()` on the Application and Infrastructure assemblies to assert they do not reference forbidden `TaskHub.*` assemblies.
The test project references the three production projects so their assemblies are loaded; the production projects never reference the test project.
*Alternatives:* NetArchTest/ArchUnitNET — rejected: new dependency, and they inspect types/assemblies, not declared project references, and the requirement is project-level; they remain an option when namespace-level rules are needed. `dotnet list reference` via process invocation — rejected: slower and brittle.

### 5. Tests are plain xUnit with no extra packages
Only the template's `Microsoft.NET.Test.Sdk`, `xunit`, and `xunit.runner.visualstudio` are used (xUnit major version as produced by the SDK's `xunit` template; v2 or v3 is acceptable).

### 6. Api is a minimal controller host
`Program.cs` calls `AddControllers()`, builds, `MapControllers()`, and runs. `UseHttpsRedirection` is omitted for now: with an http-only local profile it only emits a warning, and transport security (HTTPS/HSTS) is a deployment and security concern for a later change. The Api references Application and Infrastructure in the project file but registers nothing from them, because neither contains code yet. `launchSettings.json` keeps `http` and `https` profiles with fixed local ports; no secrets or `appsettings` values beyond the default logging section.

### 7. README is updated in place
Retain the existing overview text and add the sections required by the spec. Stack and capability sections are split into "Current" and "Planned" lists to prevent implying unimplemented features exist.

### 8. `.gitignore` is verified, not rewritten
The existing file appears to be the standard Visual Studio template (covers `bin/`, `obj/`, `.vs/`). Verify by building and checking `git status`; add entries (e.g. `.idea/`, `.vscode/`) only if missing.

## Risks / Trade-offs

- **[No .NET 10 SDK on this machine]** `global.json` will make every `dotnet` command fail here until one is installed → install the .NET 10 SDK (e.g. `winget install Microsoft.DotNet.SDK.10`) as the first implementation task, and document it in the README prerequisites. If installation is impossible, the pin must be relaxed, which requires revisiting the spec.
- **[Template drift]** Template output varies across SDK patch versions (e.g. OpenAPI packages, xUnit version) → review generated files and remove anything not required.
- **[Empty libraries]** Application and Infrastructure contain no source files; an SDK-style project still builds, and architecture tests load their assemblies via the project reference → if an empty assembly proves problematic to load, reference a marker type only in the tests, not production code.
- **[No HTTPS redirection]** Acceptable while the API is local-only → revisit in the authentication/hardening change.
- **[Hand-rolled architecture tests]** Slightly more code than a library → keeps zero extra dependencies; small and readable.
