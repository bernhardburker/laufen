# Closed-Loop Coach Simulation & Quality Scorecard (`Laufen.Cli simulate-loop`)

**Status:** Implemented in `dotnet/` (`Laufen.Domain`, `Laufen.Infrastructure`, `Laufen.Cli`, `Laufen.Tests`)  
**Related Specs:** [`DOTNET_AGENTIC_COACH_DESIGN.md`](DOTNET_AGENTIC_COACH_DESIGN.md), [`SYSTEM_SPEC.md`](SYSTEM_SPEC.md), [`AGENTIC_SIMULATION_PLAN.md`](AGENTIC_SIMULATION_PLAN.md)

---

## 1. Purpose

While [`Laufen.Cli simulate`](../dotnet/src/Laufen.Domain/AutopilotSimulation.cs) stress-tests short, scripted 3–8 day crisis scenarios, **`simulate-loop`** runs a **closed-loop multi-week simulation** (`7–210` days / `1–30` weeks) pairing a dynamic athlete digital twin with the real `.NET` 14-day Autopilot Coach (`RollingAutopilotStrategy` + `AutopilotHysteresisEvaluator` + `AutopilotScheduleGatekeeper`).

It answers two questions simultaneously:
1. **Coach Evaluation (`COACH-Q1`..`COACH-Q6`)**: Does the Coach progressively build volume/intensity when the athlete is consistent, insert 3:1 deload weeks, respect `80/20` macro balance when sessions are missed, throttle quality on chronic Zone 3 drift, and self-heal after illness without violating Coaching DNA?
2. **Trajectory Comparison**: How do fitness (`CTL`), fatigue (`ATL`), form (`TSB`), and weekly volume evolve under the athlete's empirical status quo versus consistent `3x/week` execution or stress personas?

---

## 2. Dynamic Personas (`EmpiricalPersonaExtractor`)

`EmpiricalPersonaExtractor.ExtractBaseline()` inspects the athlete's trailing 8 weeks of `intervals_activities.json` and `intervals_wellness.json` (strictly `<= startDate - 1`) to derive observed run frequency, execution probability, Z1/Z2 discipline, median base pace/duration, and resting HR/HRV baselines. From this baseline, four contrast personas are generated:

| Persona Key | Behavior Profile | Purpose |
| :--- | :--- | :--- |
| `empirical_status_quo` | Mirrors observed historical run frequency, adherence, and Z3 drift rate. | Baseline comparison ("if I keep running like recently"). |
| `compliant_3x` | Executes ~94% of planned sessions cleanly with strict Z1/Z2 discipline (5% drift). | Tests whether the Coach progresses cleanly and schedules 3:1 deloads. |
| `eager_overpacer` | Runs ~92% of planned sessions but pushes 70% of easy Z2 runs into Zone 3 with occasional strain notes. | Tests whether the Coach detects chronic grey-zone drift and holds back quality. |
| `disrupted_real_life` | Mixes missed workdays, 30m time-crunch Telegram overrides, spontaneous watch swaps, and a 4-day illness (`SickHold -> ReEntry -> Normal`). | Stress-tests multi-week self-healing and re-entry gating. |

Preset selections:
- `--persona core`: runs `empirical_status_quo` + `compliant_3x`
- `--persona all`: runs all four personas
- `--persona <p1,p2>`: runs any comma-separated subset

---

## 3. Daily Closed-Loop Lifecycle (`ClosedLoopCoachSimulator`)

For each simulated day `t` (reproducible via `--seed <N>`):
1. **Morning Wellness**: Synthesizes reactive `RestingHr`, `Hrv`, `SleepScore`, and optional illness comments responding to accumulated `TSB` fatigue or active illness episodes.
2. **06:00 Morning Sync**: Evaluates `AutopilotHysteresisEvaluator` (including `sick_hold_recovery_ready` and `deload_rebalance_due`); invokes the Coach only when a meaningful trigger fires.
3. **08:30 Optional Telegram Override**: Injects illness onset/recovery messages, fatigue rest requests (`TSB <= -14`), or weekday 30m time-crunch overrides.
4. **17:00 Run Execution**: Decides whether the planned workout is completed cleanly, overpaced into Z3, missed, or replaced by a spontaneous watch workout swap, then evaluates `PostRunReviewCalculator` and updates Banister `CTL`/`ATL`/`TSB`.
5. **17:30 Post-Run Rebalance**: Invokes `post_run` Coach reconciliation and runs `AutopilotSimulationAuditor` (`AUDIT-01`..`AUDIT-07`).

---

## 4. Coach Quality Scorecard (`CoachQualityEvaluator`)

At the end of the horizon, `CoachQualityEvaluator` scores the Coach across six weighted dimensions (`0–100`):

| Code | Weight | Dimension | What It Checks |
| :--- | ---: | :--- | :--- |
| `COACH-Q1` | 25% | Safety & Gatekeeper Compliance | Zero `AUDIT-01`..`AUDIT-07` violations and first-attempt JSON/validator acceptance rate (`>= 85%`). |
| `COACH-Q2` | 20% | Aerobic Progression vs. Stagnation | Stepwise progression when compliant (`>= 82%` adherence) toward `goals.mesocycle` without exceeding time budgets or escalating during inconsistency. |
| `COACH-Q3` | 15% | Load Ramp & Spike Control | Guards against abrupt week-over-week planned TSS jumps (`> 20%` warn, `> 32%` fail). |
| `COACH-Q4` | 20% | Deload & Fatigue Stewardship | Enforces systematic deloads after 3 consecutive build weeks (`SYSTEM_SPEC.md` §3.3) and blocks quality workouts when `TSB <= -15`. |
| `COACH-Q5` | 10% | 80/20 Macro Stimulus Balance | Prevents excessive quality density (`> 45%` or `>= 2` quality sessions in `<= 3`-run weeks). |
| `COACH-Q6` | 10% | Execution Feedback & Anti-Churn | Ensures the 7-day watch window never runs empty in `Normal` state, checks grey-zone throttling, and monitors LLM calls/week. |

---

## 5. CLI Usage & Artifacts

Run from the repository root (using `--no-build` after building `dotnet/Laufen.sln`, or `dotnet run`):

```bash
# Fast offline check across all 4 personas over 12 weeks (deterministic stub)
dotnet run --project dotnet/src/Laufen.Cli/Laufen.Cli.csproj -- simulate-loop \
  --athlete berni --persona all --weeks 12 --provider stub --seed 42 \
  --output-dir simulations/stub-12w

# Live LLM evaluation (core comparison over 4 weeks via Gemini API or agy)
dotnet run --project dotnet/src/Laufen.Cli/Laufen.Cli.csproj -- simulate-loop \
  --athlete berni --persona core --days 28 --provider gemini --seed 42 \
  --output-dir simulations/live-4w
```

### Key Options
- `--athlete <slug>`: Target athlete profile in `athletes/<slug>/` (defaults to registry default).
- `--persona <name|core|all>`: Persona selection (default: `core`).
- `--weeks <N>` / `--days <N>`: Horizon length (`7–210` days; default: 4 weeks).
- `--ref-date <YYYY-MM-DD>`: Simulation start date (defaults to day after latest local activity/wellness).
- `--seed <N>`: Deterministic RNG seed (default: `42`).
- `--provider <stub|agy|gemini>` & `--model <name>`: LLM backend (`stub` default for `simulate-loop`; `gemini` uses `GEMINI_API_KEY` from `.env` for fast multi-week runs).
- `--output-dir <path>`: Writes `comparison_report.md`, `comparison.json`, and per-persona `<persona>/report.md` + `timeline.json`.
- `--json` / `--markdown`: Emit machine-readable JSON or Markdown comparison directly to `stdout`.
