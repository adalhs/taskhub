# Tasks

## 1. Toolchain and solution scaffolding

- [x] 1.1 Install a .NET 10 SDK and verify `dotnet --list-sdks` shows a 10.0.x entry
- [x] 1.2 Add `global.json` (SDK `10.0.100`, `rollForward: latestFeature`, `allowPrerelease: false`) and verify `dotnet --version` in the repo root prints a 10.0.x version
- [x] 1.3 Create `TaskHub.slnx` at the repo root and the four projects (`dotnet new webapi --use-controllers --no-openapi` for Api, `classlib` for Application and Infrastructure, `xunit` for Tests) in `src/` and `tests/`; add all to the solution and verify `dotnet sln list` shows the four projects, each targeting `net10.0`
- [x] 1.4 Add project references (Api ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â‚¬Å¾Ã‚Â¢ Application, Infrastructure; Infrastructure ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â‚¬Å¾Ã‚Â¢ Application; Tests ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â‚¬Å¾Ã‚Â¢ Api, Application, Infrastructure) and verify `dotnet build` succeeds

## 2. Template cleanup and Api baseline

- [x] 2.1 Delete `Class1.cs` from Application and Infrastructure, the sample `UnitTest1.cs`, and the weather forecast model/controller and sample `.http` file from Api; remove any OpenAPI package reference; verify no sample types remain with a search for `WeatherForecast` and `Class1`
- [x] 2.2 Reduce `Program.cs` to `AddControllers`, `MapControllers`, `Run` (no HTTPS redirection, no OpenAPI); keep `appsettings*.json` free of secrets; verify `dotnet build` reports 0 warnings and 0 errors
- [x] 2.3 Start the API with `dotnet run --project src/TaskHub.Api`, and verify it listens on the configured URL, `GET /weatherforecast` returns 404, and no external service or credential is needed; stop the process afterwards

## 3. Architecture tests

- [x] 3.1 Add a test helper that finds the repo root (by locating `global.json`) and builds the project reference graph from the `.csproj` files, with a transitive-closure helper; verify with a test that the graph contains all four projects
- [x] 3.2 Add project-reference tests for each rule: Application references no solution project (directly or transitively), Infrastructure references only Application, Api references only Application/Infrastructure, no production project references Tests; verify all pass
- [x] 3.3 Add assembly-reference tests asserting the Application assembly references no other `TaskHub.*` assembly and the Infrastructure assembly references only `TaskHub.Application`; verify they pass
- [x] 3.4 Prove the tests detect violations: add temporary forbidden references (e.g. Application ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â‚¬Å¾Ã‚Â¢ Infrastructure, Infrastructure ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â‚¬Å¾Ã‚Â¢ Api, Api ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€šÃ‚Â ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â‚¬Å¾Ã‚Â¢ Tests, and a transitive case), confirm the matching tests fail, then revert; verify `git status` shows no leftover change to the csproj files
- [x] 3.5 Run `dotnet test` and verify all tests pass with 0 warnings

## 4. Documentation and repository hygiene

- [x] 4.1 Update `README.md`: overview, planned capabilities (labelled as planned), current vs. intended stack, solution structure and responsibilities, dependency rules, prerequisites with the .NET 10 SDK version, and clone/restore/build/run/test commands; verify every documented command runs as written from a fresh shell
- [x] 4.2 Build, then run `git status` and verify no `bin/`, `obj/`, `.vs/`, or user-specific files are untracked; add `.gitignore` entries only if any appear
- [x] 4.3 Verify a clean clone works: clone into a temp directory, run `dotnet restore`, `dotnet build --no-restore` (0 warnings), and `dotnet test --no-build`; then delete the temp directory

## Workflow follow-up

- Archive the change after review and verification.
