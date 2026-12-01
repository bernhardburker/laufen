# Coach Personalization & Individual Progress Steering Plan

**Date:** 2026-11-30  
**Status:** In Progress (Step 1 & Slice 0 complete; Step 4 daily shadow active)  
**Related Specifications:**
- [`DOTNET_AGENTIC_COACH_DESIGN.md`](DOTNET_AGENTIC_COACH_DESIGN.md) — Target .NET Agentic-First Coach & 14-Day Autopilot Architecture
- [`DOTNET_MIGRATION_PLAN.md`](DOTNET_MIGRATION_PLAN.md) — Iterative .NET Migration & Discovery Log
- [`SYSTEM_SPEC.md`](SYSTEM_SPEC.md) — Authoritative Coaching DNA & Physiological Invariants

---

## 1. Current Status Overview

| Plan Step | Status | Implemented vs. Remaining Scope |
| :--- | :--- | :--- |
| **Step 1: Athlete Profile -> Dossier** | **Done** | Structured 3-horizon `goals`, `time_budget_minutes`, `preferred_quality_variety`, `constraints` (`["no_hills"]`), `allow_consecutive_run_days: true`, and soft `preferred_run_days` (`["tuesday", "thursday", "sunday"]`) configured in [`../athletes/berni/athlete.json`](../athletes/berni/athlete.json). Quality-only `QualityPaceTargetsMinPerKm` filtering (`CoachIntelligenceDossierBuilder`), soft run-day/spacing prompt guidance ([`../dotnet/src/Laufen.Domain/AutopilotCoach.cs`](../dotnet/src/Laufen.Domain/AutopilotCoach.cs)), and 3-horizon `WriteDossierText` rendering ([`../dotnet/src/Laufen.Cli/LaufenCliRunner.cs`](../dotnet/src/Laufen.Cli/LaufenCliRunner.cs)) are complete and tested. |
| **Step 2: Dossier Telemetry Enrichment** | **Open** | Zero enrichment fields wired into `BaseSessionSummary`, `QualitySessionSummary`, or `StimulusProgressionDossier` yet. |
| **Step 3: Rules -> Safety Guardrails** | **Partially Done** | Duration-tiered break re-entry (`4c2104d`: `7–13d -> 1 clean base run`, `>= 14d` or post-`SickHold -> 2 runs`) plus Slice 0 break-window complaint/illness escalation (`HasBreakHealthClue`) across [`../dotnet/src/Laufen.Domain/CoachIntelligenceDossier.cs`](../dotnet/src/Laufen.Domain/CoachIntelligenceDossier.cs), [`../dotnet/src/Laufen.Domain/AutopilotSchedule.cs`](../dotnet/src/Laufen.Domain/AutopilotSchedule.cs), [`../dotnet/src/Laufen.Domain/AutopilotCoach.cs`](../dotnet/src/Laufen.Domain/AutopilotCoach.cs), [`../dotnet/src/Laufen.Domain/AutopilotSimulation.cs`](../dotnet/src/Laufen.Domain/AutopilotSimulation.cs), and [`../dotnet/src/Laufen.Infrastructure/SimulationStubLlmClient.cs`](../dotnet/src/Laufen.Infrastructure/SimulationStubLlmClient.cs), verified by [`../dotnet/tests/Laufen.Tests/CoachIntelligenceDossierTests.cs`](../dotnet/tests/Laufen.Tests/CoachIntelligenceDossierTests.cs) and [`../dotnet/tests/Laufen.Tests/AutopilotScheduleTests.cs`](../dotnet/tests/Laufen.Tests/AutopilotScheduleTests.cs). **Remaining:** advisory `StageMilestones`, profile-driven frequency prompt, multi-day creeping-fatigue hysteresis. |
| **Step 4: Validation & Cutover** | **Active (Shadow Running)** | [`../.github/workflows/dotnet-shadow-run.yml`](../.github/workflows/dotnet-shadow-run.yml) is live (shadow runs logged starting `2026-11-28`). **Remaining:** historical replay benchmark suite, multi-week shadow review, `berni-test` Telegram staging soak (`W-37`), and production cutover. |

---

## 2. Problem Statement & Real-Data Audit Findings

With the .NET 11 migration, the monolithic Python coach was split into two focused roles (`RollingAutopilotCoach` for 14-day planning and `ProgressNarrator` for post-run/transition commentary) backed by a deterministic `CoachIntelligenceDossier` and strict Coaching DNA gatekeepers ([`../dotnet/src/Laufen.Domain/WorkoutModalityValidator.cs`](../dotnet/src/Laufen.Domain/WorkoutModalityValidator.cs)).

While the **safety, profile-wiring, and anti-churn foundations** are in place, auditing the current implementation against [`../athletes/berni/intervals_activities.json`](../athletes/berni/intervals_activities.json), [`../athletes/berni/intervals_wellness.json`](../athletes/berni/intervals_wellness.json), and [`../athletes/berni/athlete.json`](../athletes/berni/athlete.json) reveals what has been closed and which telemetry and guardrail gaps remain:

### 2.1 Individual Context & Progress Signals in `CoachIntelligenceDossier`

- **Goals, Time Budgets & Schedule Preferences (Resolved in `d046660` + Slice 0):**
  - `goals` (3-horizon `long_term`, `mesocycle`, `process`), `time_budget_minutes`, `allow_consecutive_run_days: true`, and soft `preferred_run_days` (`["tuesday", "thursday", "sunday"]`) are populated in [`../athletes/berni/athlete.json`](../athletes/berni/athlete.json), wired into `AthleteDossierSummary` and `AutopilotPromptBuilder`, and rendered cleanly by `LaufenCliRunner.WriteDossierText` ([`../dotnet/src/Laufen.Cli/LaufenCliRunner.cs`](../dotnet/src/Laufen.Cli/LaufenCliRunner.cs)).
  - Quality-only pace anchors (`QualityPaceTargetsMinPerKm`, preserving `intervals_1k` and `tempo_run` while filtering out aerobic keys such as `easy_run` and `long_run`) are now exposed without risking aerobic pace-leakage under [`SYSTEM_SPEC.md`](SYSTEM_SPEC.md) §3.1.
- **Real Telemetry Coverage (`athletes/berni/`):**
  - **High-signal present data:** `icu_rpe` & `feel` (`22/119` runs overall, `10/10` recent runs), `average_stance_time` (`38/119` runs overall, `10/10` recent runs), `total_elevation_gain` (`79/119` runs overall, `10/10` recent runs), and wellness `restingHR`/`hrv`/`sleepSecs` (`31/31` days, `100%`).
  - **Scale inversion pitfall (`feel`):** Intervals.icu `feel` uses `1 = Strong` .. `5 = Weak` (inverted compared to an intuitive `5 = best` scale—for example, `feel: 4` on the aborted `2026-10-30` run vs. `feel: 2` on the `2026-10-23` threshold run). It must be explicitly labeled or mapped before passing to the LLM.
  - **Sparse or absent fields in `berni` today:** `icu_hrr` (`4/119` runs), wellness `soreness`/`fatigue`/`stress`/`comments` (`0/31` days), and `has_weather == true` (`0/119` runs). Raw wrist-sensor `average_temp` (e.g., `23.5 °C` on `2026-11-22` with `has_weather: false`) is currently excluded from the dossier and must only be exposed when `has_weather == true`.
  - **Short-interval pace summaries:** Intervals.icu `interval_summary` stores only duration and HR (e.g., `"4x 7m40s 150bpm"`), not pace. Extracting per-interval pace requires stream-level analysis (`streams/<id>.json`) and is deferred from Step 2 to avoid scope creep.
- **8-Week Volume History:**
  - `MacroTrends4Weeks` is currently sent only to `ProgressNarrator` ([`../dotnet/src/Laufen.Domain/ProgressNarrator.cs`](../dotnet/src/Laufen.Domain/ProgressNarrator.cs)), not to `RollingAutopilotCoach`. Meanwhile, `PhysiologicalCalculator.AggregateWeeklyTrends(..., maxWeeks: 8)` ([`../dotnet/src/Laufen.Domain/PhysiologicalMetrics.cs`](../dotnet/src/Laufen.Domain/PhysiologicalMetrics.cs)) already exists; only a compact projection into `CoachIntelligenceDossier` (omitting full per-zone arrays to avoid token bloat) is missing.
- **Missing Next-Day Recovery Delta (`t+1`):**
  - No per-session `t+1` wellness response (`NextDayRhrDelta`, `NextDayHrvRatio`, `NextDaySleepHours`) is attached to recent sessions yet to show how the athlete personally absorbs specific stimuli.

### 2.2 Rigid Rules Overriding Coaching Judgment

- **Tiered Break Re-Entry Guardrail (Resolved in `4c2104d` + Slice 0):**
  - `CoachIntelligenceDossierBuilder.GetRequiredCleanBaseRunsForBreak` and `HasBreakHealthClue` ([`../dotnet/src/Laufen.Domain/CoachIntelligenceDossier.cs`](../dotnet/src/Laufen.Domain/CoachIntelligenceDossier.cs)) now require `1` clean base run after clean `7–13d` breaks and escalate to `2` clean base runs whenever a break is `>= 14d`, post-`SickHold`, or accompanied by break-window complaint/illness clues (`c.Date >= RecentBreakStartDate`).
- **Formulaic `StageMilestones` & Consumer Coupling ([`../dotnet/src/Laufen.Domain/StageMilestones.cs`](../dotnet/src/Laufen.Domain/StageMilestones.cs)):**
  - `StageMilestoneEvaluator` honors `goals.mesocycle.target_long_run_min` and `goals.process.time_budget_minutes.weekend` (`d046660`), but deterministic `+5 min` increments, `<= 6 bpm` drift caps, `20–30 min` Z4+ clamps, and `2 * TargetRunsPerWeek` consistency remain fixed.
  - Because [`../dotnet/src/Laufen.Domain/CutoverAudit.cs`](../dotnet/src/Laufen.Domain/CutoverAudit.cs) (`DOSSIER-03`), [`../dotnet/src/Laufen.Domain/DashboardHtmlRenderer.cs`](../dotnet/src/Laufen.Domain/DashboardHtmlRenderer.cs), and [`../dotnet/src/Laufen.Domain/DecisionTracePresenter.cs`](../dotnet/src/Laufen.Domain/DecisionTracePresenter.cs) currently expect `3` `ActiveMilestones` items, decoupling must preserve dashboard/audit compatibility (e.g., framing `StageMilestones` as advisory diagnostic benchmarks while coach-owned targets in `BlockCompass` drive planning).
- **Hardcoded Frequency & Single-Threshold Hysteresis Cliffs:**
  - `AutopilotPromptBuilder.BuildSystemPrompt()` ([`../dotnet/src/Laufen.Domain/AutopilotCoach.cs`](../dotnet/src/Laufen.Domain/AutopilotCoach.cs)) still instructs `Plan ~3 sessions in Days 1-7 and ~3 sessions in Days 8-14`, discouraging individualized deload weeks or frequency adjustments.
  - `AutopilotHysteresisEvaluator` ([`../dotnet/src/Laufen.Domain/AutopilotOrchestrator.cs`](../dotnet/src/Laufen.Domain/AutopilotOrchestrator.cs)) triggers only on single-day spikes (`RestingHrDelta >= 3.0`, `HrvBaselineRatio < 0.85`, `SleepHoursDelta <= -1.5`) and checks hardcoded `uncompletedWatchWorkouts.Count < 2` despite `Readiness.ThreeDayTrend` already existing in the dossier.

---

## 3. Incremental Implementation Roadmap (Slices 0–4)

```mermaid
flowchart LR
    S0["Slice 0: Close WIP Re-Entry\n& Remaining Profile Gaps"] --> S1["Slice 1: Dossier Telemetry\n& 8w Volume Corridor"]
    S1 --> S2["Slice 2: Next-Day Cost\n& Multi-Day Hysteresis"]
    S2 --> S3["Slice 3: Advisory Milestones\n& Profile-Driven Frequency"]
    S3 --> S4["Slice 4: Replay Benchmarks,\nShadow Review & Cutover"]
```

### Slice 0 — Close WIP Re-Entry & Remaining Step 1 Profile Gaps
- [x] Structured 3-horizon `goals` & `time_budget_minutes` corridors (`d046660`)
- [x] Duration-tiered break re-entry (`4c2104d`) + Slice 0 complaint/illness break-window escalation (`HasBreakHealthClue`: `7–13d` clean -> `1`, `>= 14d` / `SickHold` / break-window complaint or illness -> `2`), verified across [`../dotnet/tests/Laufen.Tests/CoachIntelligenceDossierTests.cs`](../dotnet/tests/Laufen.Tests/CoachIntelligenceDossierTests.cs) and [`../dotnet/tests/Laufen.Tests/AutopilotScheduleTests.cs`](../dotnet/tests/Laufen.Tests/AutopilotScheduleTests.cs)
- [x] Confirmed and configured `allow_consecutive_run_days: true` and soft `preferred_run_days: ["tuesday", "thursday", "sunday"]` in [`../athletes/berni/athlete.json`](../athletes/berni/athlete.json) plus soft anchor & rest-day spacing guidance in [`../dotnet/src/Laufen.Domain/AutopilotCoach.cs`](../dotnet/src/Laufen.Domain/AutopilotCoach.cs) (keeping recurring physical complaints note-driven)
- [x] Surfaced **quality-only** `QualityPaceTargetsMinPerKm` (`intervals_1k`, `tempo_run`; excluding aerobic `easy_run` and `long_run`) in `AthleteDossierSummary` and prompt rules, verified in [`../dotnet/tests/Laufen.Tests/AutopilotCoachTests.cs`](../dotnet/tests/Laufen.Tests/AutopilotCoachTests.cs)
- [x] Updated `LaufenCliRunner.WriteDossierText` ([`../dotnet/src/Laufen.Cli/LaufenCliRunner.cs`](../dotnet/src/Laufen.Cli/LaufenCliRunner.cs)) to render 3-horizon goals, budget corridors, and schedule/pace hints cleanly, verified in [`../dotnet/tests/Laufen.Tests/CliRunnerTests.cs`](../dotnet/tests/Laufen.Tests/CliRunnerTests.cs)
- [x] Hardened legacy Python profile sync ([`../src/integrations/sync_athlete.py`](../src/integrations/sync_athlete.py)) to preserve all custom `.NET` personalization keys (`goals`, `time_budgets`, `preferred_run_days`, `allow_consecutive_run_days`, etc.) and added offline `--merge-config` integration in [`../.github/workflows/deploy-burkerserver.yml`](../.github/workflows/deploy-burkerserver.yml), co-updated [`../src/core/contracts.py`](../src/core/contracts.py), and covered with BDD scenarios in [`../tests/sync_athlete.feature`](../tests/sync_athlete.feature)

### Slice 1 — High-Signal Dossier Telemetry Enrichment (Step 2a)
- [ ] Add `Rpe` (`icu_rpe`), explicitly labeled `Feel` (`1=Strong..5=Weak` or semantic tag), `CadenceSpm` (on `BaseSessionSummary`), `AverageStanceTimeMs` (`average_stance_time`), `ElevationGainM` (`total_elevation_gain`), and nullable `HrrBpm` (`icu_hrr.hrr`) to `BaseSessionSummary` and `QualitySessionSummary`.
- [ ] Add a compact **8-week weekly volume summary** (week, runs, km, minutes, load, Z1/Z2%) to `StimulusProgressionDossier` by reusing `PhysiologicalCalculator.AggregateWeeklyTrends(..., maxWeeks: 8)` without duplicating full zone-breakdown arrays.
- [ ] Keep `AverageTemp` excluded unless `has_weather == true`, and defer stream-based short-interval pace extraction until shadow evidence proves a concrete need.

### Slice 2 — Next-Day Recovery Delta & Multi-Day Fatigue Hysteresis (Step 2b + 3c)
- [ ] Add per-session `t+1` recovery response (`NextDayRhrDelta`, `NextDayHrvRatio`, `NextDaySleepHours` for confounder visibility; nullable `NextDaySoreness`/`NextDayFatigue`) to recent sessions using [`../athletes/berni/intervals_wellness.json`](../athletes/berni/intervals_wellness.json).
- [ ] Extend `AutopilotHysteresisEvaluator` ([`../dotnet/src/Laufen.Domain/AutopilotOrchestrator.cs`](../dotnet/src/Laufen.Domain/AutopilotOrchestrator.cs)) with multi-day creeping-fatigue detection using `Readiness.ThreeDayTrend` (e.g., 3-day elevated RHR / suppressed HRV / cumulative sleep deficit or combined moderate yellow flags) and make `watch_window_underfilled` profile-aware (`TargetRunsPerWeek`).

### Slice 3 — Rules to Advisory Guardrails (Step 3a + 3b)
- [ ] Replace hardcoded `~3 sessions` in `AutopilotPromptBuilder` ([`../dotnet/src/Laufen.Domain/AutopilotCoach.cs`](../dotnet/src/Laufen.Domain/AutopilotCoach.cs)) with profile-driven volume/frequency guidance that explicitly permits deliberate deload weeks and recovery reductions.
- [ ] Reframe `StageMilestones` as advisory diagnostic benchmarks in the planner prompt while letting `BlockCompass` (`base_milestone`, `quality_milestone`) drive adaptive progression targets (preserving `CutoverAudit` `DOSSIER-03`, `DashboardHtmlRenderer`, and `DecisionTracePresenter` compatibility).

### Slice 4 — Historical Replay Benchmarks, Shadow Observation & Cutover (Step 4)
- [x] Live daily read-only `.NET` shadow run active ([`../.github/workflows/dotnet-shadow-run.yml`](../.github/workflows/dotnet-shadow-run.yml), shadow runs logged starting `2026-11-28`).
- [ ] Define a repeatable dry-run replay benchmark set across key `berni` dates (`2026-10-30` cramp abort, `2026-11-12` threshold, `2026-11-22` back-injury re-entry, `2026-11-28` build) to diff `rationale`, `BlockCompass`, and 14-day schedules after each slice.
- [ ] Observe 7–14 days of live shadow logs (`comparison_history.md`), complete the `berni-test` Telegram staging soak (`W-37`), and execute cutover of [`../dotnet/deploy/laufen-dotnet-daemon.service`](../dotnet/deploy/laufen-dotnet-daemon.service), Pages deployment, and [`../run`](../run).

---

## 4. Resolved Athlete Inputs

All initial profile decisions for [`../athletes/berni/athlete.json`](../athletes/berni/athlete.json) are resolved (`d046660` + Slice 0):
- **Primary Goals (3-Horizon):** `5k_10k_speed_and_aerobic_efficiency` (`5.0` / `10.0 km`, excluding `21.1` / `42.2 km`), `60m` Z2 at `06:00/km` long-term efficiency marker, varied flat-terrain quality rotation.
- **Time Budgets & Constraints:** `weekday: [35, 55]` min, `weekend: [50, 90]` min, `constraints: ["no_hills"]`, `load_tolerance: "normal"`.
- **`preferred_run_days`:** Soft default anchor grid `["tuesday", "thursday", "sunday"]`.
- **`allow_consecutive_run_days`:** `true` (defaulting to rest days between runs at `<= 3` runs/week while permitting consecutive days when needed).
- **Physical Watch-Items (lower back, calves/cramps):** Kept intentionally dynamic via activity notes, `RecentContextClues`, and `BlockCompass.ObservedAthletePatterns` rather than static `athlete.json` constraints.
