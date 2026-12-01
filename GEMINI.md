# Development & Quality Guidelines

## Runtime Policy: Active .NET 11 vs. Frozen Legacy Python
- **Active Codebase — .NET 11 ([`dotnet/Laufen.sln`](dotnet/Laufen.sln))**: All new features, coaching enhancements, domain rules, CLI commands, and bug fixes **MUST** be implemented exclusively in C# / **.NET 11 (`net11.0`)** under `dotnet/`.
- **Frozen Legacy Runtime — Python ([`src/`](src/) & [`tests/`](tests/))**: The Python implementation (`src/`, `tests/`, and Python-backed `./run` subcommands) is **frozen / legacy**. It continues running the legacy production deployment (`~/dockerContainer/laufen`) until the .NET shadow/staging cutover completes, after which it will be retired and removed.
- **Change Boundary**: Do **not** add new features to Python. Modify Python files only when explicitly requested for critical production hotfixes, shared JSON contract/config compatibility (e.g., [`src/core/contracts.py`](src/core/contracts.py)), or documentation/drift-check maintenance.

## Language & Coding Conventions
- **English Only for Code & Docs**: All source code (C# and legacy Python), scripts, identifiers, comments, XML docs/docstrings, git commit messages, tests, and technical documentation must be written in **English**, even when the chat conversation is in German or another language.
- **No Absolute Filepaths in Repository Files**: Never use machine-specific absolute paths (`/home/...`, `/mnt/...`, or `file:///...`) inside repository Markdown files, configurations, or tests. Always use clean relative paths.
- **.NET 11 Engineering Standards ([`dotnet/Directory.Build.props`](dotnet/Directory.Build.props))**:
  - Target `net11.0` (`LangVersion=preview`, SDK pinned via [`dotnet/global.json`](dotnet/global.json)) with `Nullable=enable`, `TreatWarningsAsErrors=true`, `AnalysisLevel=latest-recommended`, and `EnforceCodeStyleInBuild=true`.
  - Keep `Laufen.Domain` pure: no file/network I/O and no hidden system clock calls (`DateTime.Now`/`DateTime.Today`) — always inject explicit `DateOnly refDate` or `IDaemonClock`.
  - Preserve strict JSON deserialization (`StrictJsonLoader`) and explicit `required` vs. nullable (`T?`) contract modeling rather than silent fallbacks.

## Agent Context Router & Authoritative Ground Truth
Before implementing features, modifying pipelines, or evaluating domain questions, consult the authoritative specifications and compare user statements against system invariants:
- **[`docs/SYSTEM_SPEC.md`](docs/SYSTEM_SPEC.md)**: **Authoritative Domain & Coaching DNA Spec.** Coaching DNA (strict HR vs. Pace separation, Run-Walk biomechanics, de-dogmatized 80/20 macro compass, athlete-configurable periodization/goals in `athlete.json`), physiological formulas (AEF, Banister CTL/ATL/TSB, Riegel exponent), and operational invariants. Explicitly flag conflicts before proceeding.
- **[`docs/DOTNET_AGENTIC_COACH_DESIGN.md`](docs/DOTNET_AGENTIC_COACH_DESIGN.md)**: **Authoritative .NET 11 Autopilot Architecture.** Target design for `RollingAutopilotCoach` (self-healing 14-day schedule, `auto` vs. `user_locked` ownership, Same-Day Intraday Freeze, `SickHold -> ReEntry -> Normal` state machine, anti-churn hysteresis), decoupled Role 2 `ProgressNarrator`, and v2 14-day `StageMilestones`.
- **[`docs/DOTNET_MIGRATION_PLAN.md`](docs/DOTNET_MIGRATION_PLAN.md)**: **.NET 11 Migration Status & Discovered Weaknesses Log (`W-01`+).** Tracks completed migration slices, shadow/staging readiness, strict-typing schema findings, and iteration hygiene.
- **[`dotnet/Laufen.sln`](dotnet/Laufen.sln)**: **Active .NET 11 Solution** (`Laufen.Domain`, `Laufen.Infrastructure`, `Laufen.Cli`, `Laufen.Tests`).
- **[`docs/ARCHITECTURE_REVIEW_AND_FINDINGS.md`](docs/ARCHITECTURE_REVIEW_AND_FINDINGS.md)**: **Legacy Architecture Findings & Convergence Backlog.** Historical handoff defects addressed by the .NET 11 autopilot design.
- **[`src/core/contracts.py`](src/core/contracts.py)**: **Legacy Python Executable Data Contracts.** Reference `TypedDict` validators used by legacy Python pipelines and `tests/documentation_integrity.feature` (authoritative active contracts live in `dotnet/src/Laufen.Domain/`).
- **[`tests/README.md`](tests/README.md)**: **Legacy Python BDD & Test Driver Architecture** (`pytest-bdd` + Driver pattern for `tests/`).
- **Ignore [`docs/archive/`](docs/archive/README.md)**: Historical plans and superseded specs in `docs/archive/` must not be used as current implementation references.

## Active .NET 11 Architecture (`dotnet/`)
```text
dotnet/
├── Laufen.sln                           # Solution root
├── global.json                          # Pinned .NET 11 SDK
├── Directory.Build.props                # net11.0, Nullable, TreatWarningsAsErrors, analyzers
├── src/
│   ├── Laufen.Domain/                   # Pure domain contracts, physiology, dossier, AST/DSL, autopilot, narrator, dashboard HTML, milestones, audit
│   ├── Laufen.Infrastructure/           # Strict JSON/workspace stores, Intervals.icu/Telegram/LLM HTTP clients, telemetry sync, daemon runner, soak harness
│   └── Laufen.Cli/                      # Central .NET CLI runner (LaufenCliRunner.cs + partial command handlers)
├── tests/
│   └── Laufen.Tests/                    # Offline NUnit 4 test suite (contracts, differential parity, invariants, simulations, mocked HTTP/LLM, soak)
└── deploy/
    └── laufen-dotnet-daemon.service     # Shadow systemd daemon unit (~/dockerContainer/laufen-dotnet)
```
- **Project Boundaries**:
  - [`dotnet/src/Laufen.Domain/Laufen.Domain.csproj`](dotnet/src/Laufen.Domain/Laufen.Domain.csproj): Zero external package dependencies and no direct I/O; owns strict domain contracts, coaching guardrails, deterministic calculators, AST modality validation, and Intervals.icu DSL compilation.
  - [`dotnet/src/Laufen.Infrastructure/Laufen.Infrastructure.csproj`](dotnet/src/Laufen.Infrastructure/Laufen.Infrastructure.csproj): References `Laufen.Domain`; owns filesystem state (`WorkspaceLayout`, `AthleteDataRepository`, `AutopilotStateStore`), HTTP clients (`IntervalsIcuClient`, `TelegramBotClient`, `LlmClients` with `agy` default and optional `gemini` fallback), `TelemetrySyncService`, `AutopilotDaemonRunner`, and `StagingSoakHarness`.
  - [`dotnet/src/Laufen.Cli/Laufen.Cli.csproj`](dotnet/src/Laufen.Cli/Laufen.Cli.csproj): Thin executable entrypoint wiring CLI arguments to domain/infrastructure services.
  - [`dotnet/tests/Laufen.Tests/Laufen.Tests.csproj`](dotnet/tests/Laufen.Tests/Laufen.Tests.csproj): NUnit 4 test project referencing `Domain`, `Infrastructure`, and `Cli`.

## Testing Policy & Scope
- **Scope**: Mandatory automated tests for all `.NET` domain modules, infrastructure integrations, CLI commands, and background workers — and for any legacy Python code if touched.
- **Primary Test Suite — .NET 11 (Default)**:
  - Framework: **NUnit 4** in [`dotnet/tests/Laufen.Tests/`](dotnet/tests/Laufen.Tests/Laufen.Tests.csproj).
  - Standard test command: **`./run dotnet-test`** (executes `dotnet test dotnet/Laufen.sln --no-restore`).
  - **External API Isolation**: Standard tests (`./run dotnet-test`) must never perform real HTTP or live LLM requests. Mock external dependencies (`StubLlmClient`, `SimulationStubLlmClient`, `NarrativeStubLlmClient`, mocked `HttpMessageHandler`) and rely on fixtures (`TestWorkspaceHelper`) and range assertions rather than hardcoded volatile live-synced telemetry.
- **Legacy Python Test Suite (Frozen / Maintenance Only)**:
  - Applies only when modifying legacy Python code (`src/`), `./run`, [`src/core/contracts.py`](src/core/contracts.py), or documentation links.
  - Follows the flat **Gherkin (`tests/*.feature`) + `pytest-bdd` + strict Test Driver pattern** (`tests/test_*.py`, [`tests/drivers.py`](tests/drivers.py); see [`tests/README.md`](tests/README.md)) and runs 100% mocked offline via `./run test`.
- **Live E2E & Staging Sandbox**: Live external API interactions are strictly restricted to designated test tenants (`berni-test`), enforced by `StagingSafetyGuard` in `.NET` and safety checks in legacy Python (`./run test:e2e`).
- **Operational Exemption**: No tests are required for operational tasks (running CLI commands, syncing/evaluating training data, generating dashboards, scheduling workouts, or adjusting local configuration).

## Environment & Toolchain Paths
- **.NET 11 SDK (Primary)**:
  - Pinned in [`dotnet/global.json`](dotnet/global.json) (`net11.0`).
  - `./run dotnet-test` automatically locates `dotnet` (`$PATH` or `~/.dotnet/dotnet`), sets `DOTNET_CLI_HOME=/tmp/dotnet-home` and `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, and runs with `--no-restore` for fast offline execution.
  - When invoking `dotnet` directly (e.g., `dotnet build`, `dotnet run`, or `dotnet restore` after NuGet changes), use `~/.dotnet/dotnet` if `dotnet` is not on `$PATH` and keep `DOTNET_CLI_HOME=/tmp/dotnet-home` in sandboxed terminals.
- **Python Environment (Legacy & Differential Parity Prerequisite)**:
  - Some differential parity tests in `Laufen.Tests` and the documentation drift check rely on `.venv`.
  - Initialize via `./init.sh` (exports `.paths.env` and `.paths.json`). Always use `.venv/bin/python` / `.venv/bin/pytest` (or `source .paths.env`) — never invoke bare `python` or `pytest`.

## Task Runner & CLI Interface
- **Central Runner ([`./run`](run))**:
  - `./run dotnet-test [ARGS...]`: **Standard test command** — runs the offline .NET 11 test suite (`dotnet/Laufen.sln`). Supports NUnit filters (e.g., `./run dotnet-test --filter FullyQualifiedName~AutopilotCoachTests`).
  - `./run test [ARGS...]`: Runs the legacy Python offline BDD test suite (including documentation & contract drift checks).
  - `./run test:e2e [ARGS...]`: Runs live Intervals.icu staging tests against `berni-test`.
  - `./run init`: Inspects the system and updates `.paths.env` / `.paths.json`.
  - **Legacy Python operational commands** (`sync`, `sync-profile`, `report`, `review`, `coach`, `trace`, `dashboard`, `preview`, `plan`, `bot`, `briefing`, `evening`, `post-run-review`, etc., supporting `--athlete <slug> | --all` via [`src/athletes.py`](src/athletes.py) and [`athletes/registry.json`](athletes/registry.json)): frozen legacy runtime commands active until cutover.
- **Active .NET 11 CLI (`Laufen.Cli`)**:
  - Run via `dotnet run --project dotnet/src/Laufen.Cli/Laufen.Cli.csproj --no-build -- <command> [options]` (or the published `Laufen.Cli` binary).
  - Core commands: `--health`, `athletes`, `report`, `markers`, `dossier`, `validate-workout`, `project-plan`, `coach-plan`, `simulate`, `narrate`, `review`, `sync-calendar`, `telegram-briefing`, `telegram-override`, `autopilot-run`, `sync-data`, `sync-profile`, `note`, `dashboard`, `daemon`, `trace`, `parity-audit`, `staging-soak`.

## Deployment & CI/CD Policy
- **Strictly No Manual Deployments**: Never perform ad-hoc manual deployments (no manual `dotnet publish` to `~/dockerContainer/laufen-dotnet/bin`, no manual `rsync` to `~/dockerContainer/laufen`, no manual copying of bundles, and no manual `systemctl --user restart` on server services).
- **Exclusively Automated via CI/CD**:
  - **.NET 11 CI & Shadow CD**: [`.github/workflows/dotnet-ci-cd.yml`](.github/workflows/dotnet-ci-cd.yml) (Release build, `dotnet test`, `parity-audit --all`, `staging-soak`, shadow publish to `~/dockerContainer/laufen-dotnet/bin`, and `--health` smoke check) and [`.github/workflows/dotnet-shadow-run.yml`](.github/workflows/dotnet-shadow-run.yml) (daily isolated shadow autopilot run & comparison). Shadow daemon unit: [`dotnet/deploy/laufen-dotnet-daemon.service`](dotnet/deploy/laufen-dotnet-daemon.service).
  - **Legacy Python Production CD**: [`.github/workflows/deploy-burkerserver.yml`](.github/workflows/deploy-burkerserver.yml) (path-whitelisted to legacy Python/config paths; runs `./run test`, staging `test:e2e`, and atomic bundle sync to `~/dockerContainer/laufen`).
- **Pipeline Integrity**: Code changes must be committed and pushed to `main` (or triggered via `workflow_dispatch`).

## Documentation Co-Update & Drift Prevention Policy
- **Mandatory Co-Update**:
  - When changing `.NET 11` domain rules, autopilot behavior, CLI commands, or contracts, update [`docs/SYSTEM_SPEC.md`](docs/SYSTEM_SPEC.md), [`docs/DOTNET_AGENTIC_COACH_DESIGN.md`](docs/DOTNET_AGENTIC_COACH_DESIGN.md), and/or [`docs/DOTNET_MIGRATION_PLAN.md`](docs/DOTNET_MIGRATION_PLAN.md) in the same task.
  - When modifying CLI subcommands in [`./run`](run), legacy JSON contracts, or workout templates in [`workouts/templates/`](workouts/templates/), also update [`src/core/contracts.py`](src/core/contracts.py), [`docs/SYSTEM_SPEC.md`](docs/SYSTEM_SPEC.md), and [`README.md`](README.md).
- **Automated Drift Verification**: [`tests/documentation_integrity.feature`](tests/documentation_integrity.feature) verifies that every relative link across active documentation (including `GEMINI.md`) resolves on disk without absolute paths, that `./run` subcommands match `./run help` and `README.md`, that workout templates are documented, and that legacy contract validators pass.

## Verification
- **Default — .NET 11 code or test changes**: Run the .NET 11 test suite before completing the task:
  ```bash
  ./run dotnet-test
  # Targeted run:
  ./run dotnet-test --filter FullyQualifiedName~<TestClassOrMethod>
  ```
  (Run `dotnet restore dotnet/Laufen.sln` first only when NuGet dependencies changed or on a clean checkout without restored assets.)
- **Legacy Python, `./run`, or shared contract changes**: Run the legacy Python BDD suite (plus `./run dotnet-test` if shared contracts or differential parity tests are affected):
  ```bash
  ./run test
  ```
- **Pure documentation-only edits (`*.md` files)**: Do **not** trigger full test/verify runs; run only the fast documentation drift check when links, CLI commands, or template references changed:
  ```bash
  .venv/bin/pytest tests/test_documentation_integrity.py
  ```
