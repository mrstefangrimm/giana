# AGENTS.md

## Overview

**giana** (*GIt ANAlysis*) is a C# / .NET 10 solution that extracts commit history and file trees via `git` CLI (`git log`, `git ls-tree`, `git remote`, `git clone`) to analyze coupling, cohesion, and author/file/commit activity.

## Repository Structure

* **`src/Giana.Src.slnx`** — Core libraries, CLI app, and unit tests (no `git` installation required for unit tests):
  * `src/api/core` (`Giana.Api.Core`): `GitLogRecord`, `LazyRecords<T>`, functional filter/transform extensions (`Calculations`), and fluent builders (`Giana.Api.Core.Fluent`).
  * `src/api/load` (`Giana.Api.Load`): `Actions` (stateless `git` process helpers) and `GitRepository` (disposable wrapper managing local/temp clones).
  * `src/api/analysis` (`Giana.Api.Analysis`): Functional analyzers (`AuthorActivity`, `FileCoupling`, `FolderCouplingAndCohesion`, `ProjectCouplingAndCohesion`, `AuthorRanking`, `CommitRanking`, `FileRanking`), `ExecutionContext`, and `[Analyzer]` / `[AnalyzerExecute]` attributes.
  * `src/api` (`Giana.Api`): NuGet package project bundling `Core`, `Load`, and `Analysis`.
  * `src/app/shared` (`Giana.App.Shared`): `Query`, `Routine`, `Calculations`, and `Actions.ExecuteAsync` for JSON-driven execution and custom analyzer loading.
  * `src/app/cmd` (`Giana.App.Cmd`): CLI entry point (`Program.cs`).
  * `src/api/*.tests`, `src/app/shared.tests`: xUnit v3 unit tests (using Microsoft.Testing.Platform).
* **`tests/Giana.Tests.slnx`** — Integration and concurrency tests (require `git` and/or network access, e.g., `Giana.Api.ReposAndBranches`, `Giana.Api.Concurrency`, `Giana.App.Concurrency`). References published `Giana.Api` / `Giana.App` NuGet packages rather than local `src/` project references, so local `src/` edits are not picked up here until packaged/updated.
* **`examples/Giana.Examples.slnx`** — Sample console applications demonstrating the functional, fluent, lazy, query, and custom-analyzer APIs (also references published `Giana.Api` / `Giana.App` NuGet packages).

## Design & Coding Conventions

* **Functional API design**: `Giana.Api` is intentionally a **functional API** built around `static` classes, extension methods (`Actions` / `Calculations`), immutable `record` types, `ImmutableList<T>` / `IImmutableList<T>`, and fluent query builders. **Do not** suggest or apply object-oriented refactorings (e.g., inheritance hierarchies, mutable stateful services, or strategy classes).
* **Language & compiler settings**:
  * All `src` projects target `net10.0` with `<ImplicitUsings>enable</ImplicitUsings>` and `<Nullable>enable</Nullable>`.
  * Prefer collection expressions (`[.. expr]`) when the target type is `ImmutableList<T>`.
  * Prefer `System.Threading.Lock` for synchronization (`lock`).
  * In `Giana.App.Shared`, alias `using ExecutionContext = Giana.Api.Analysis.ExecutionContext;` to avoid ambiguity with `System.Threading.ExecutionContext`.
* **Git process handling (`Giana.Api.Load`)**:
  * Pass arguments via `ProcessStartInfo.ArgumentList` (never raw string interpolation).
  * Drain `StandardError` asynchronously while streaming `StandardOutput`, and check `ExitCode != 0` after `WaitForExit()` (except `commitsSince` early exit, which closes `StandardOutput`/`StandardError` and waits briefly before falling back to `Kill` so child processes such as `git-remote-https.exe` exit cleanly).
* **Test placement**:
  * `src/api/load.tests` must **not** depend on a `git` installation.
  * Tests that invoke `git` belong in `tests/Giana.Api.ReposAndBranches` (`ActionsTest.cs` for local repos, `GithubTest.cs` for GitHub, `GitlabTest.cs` for GitLab).

* **CLI execution (`Giana.App.Cmd`)**:
  * Set the `GitExePath` environment variable to the `git` executable path (e.g., `C:\Program Files\Git\bin\git.exe` on Windows or `/usr/bin/git` on Linux) before running `Giana.App.Cmd`.

## Build & Test Commands

Run from `src/` (where `global.json` configures Microsoft.Testing.Platform):

```powershell
dotnet restore Giana.Src.slnx
dotnet build --no-restore Giana.Src.slnx
dotnet test --no-build --verbosity normal Giana.Src.slnx
```
