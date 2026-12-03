using System.Globalization;
using System.Text.Json;
using Laufen.Domain;
using Laufen.Infrastructure;

namespace Laufen.Cli;

public static partial class LaufenCliRunner
{
    private static int ExecuteSimulateLoop(
        ParsedCliArgs parsed,
        TextWriter stdout,
        TextWriter stderr,
        string? workingDirectory)
    {
        var layout = string.IsNullOrWhiteSpace(parsed.WorkspaceRoot)
            ? WorkspaceLayout.DiscoverFrom(workingDirectory)
            : WorkspaceLayout.FromRoot(parsed.WorkspaceRoot);
        var registry = AthleteDataRepository.LoadRegistry(layout);
        var slugs = AthleteDataRepository.ResolveTargetSlugs(registry, parsed.AthleteSlug, allActive: false);
        var slug = slugs[0];
        var data = AthleteDataRepository.LoadAthleteData(layout, registry, slug);

        IReadOnlyList<string> personaNames;
        try
        {
            personaNames = EmpiricalPersonaExtractor.ResolvePersonaSelection(parsed.Persona);
        }
        catch (ArgumentException ex)
        {
            stderr.WriteLine($"Error: {ex.Message}");
            return 1;
        }

        var horizonDays = parsed.SimulationDays ?? ((parsed.ExplicitWeeks ?? 4) * 7);
        if (horizonDays is < 7 or > 210)
        {
            stderr.WriteLine("Error: Simulation horizon must be between 7 and 210 days (--days 7..210 or --weeks 1..30).");
            return 1;
        }

        var defaultStartDate = ResolveDefaultSimulationStartDate(data);
        var startDate = parsed.RefDate ?? defaultStartDate;
        var seed = parsed.Seed ?? 42;

        var effectiveProvider = string.IsNullOrWhiteSpace(parsed.Provider) ? "stub" : parsed.Provider.Trim().ToLowerInvariant();
        ILlmClient llmClient;
        try
        {
            llmClient = effectiveProvider is "stub" or "mock" or "test"
                ? new SimulationStubLlmClient()
                : LlmClientFactory.Create(effectiveProvider, parsed.Model);
        }
        catch (ArgumentException ex)
        {
            stderr.WriteLine($"Error: {ex.Message}");
            return 1;
        }

        var baseline = EmpiricalPersonaExtractor.ExtractBaseline(
            data.Profile,
            data.Activities,
            data.WellnessRecords,
            startDate.AddDays(-1));

        var strategy = new RollingAutopilotStrategy(llmClient);
        var options = new ClosedLoopSimulationOptions
        {
            StartDate = startDate,
            HorizonDays = horizonDays,
            Seed = seed,
            MaxValidationRetries = parsed.Retries
        };

        Action<string>? progressLogger = !parsed.AsJson && !string.Equals(effectiveProvider, "stub", StringComparison.Ordinal)
            ? msg => stderr.WriteLine(msg)
            : null;

        var results = new List<ClosedLoopRunResult>(personaNames.Count);
        foreach (var pName in personaNames)
        {
            var persona = EmpiricalPersonaExtractor.BuildPersona(pName, baseline);
            var runResult = ClosedLoopCoachSimulator.RunPersonaAsync(
                data.Profile,
                slug,
                data.Activities,
                data.WellnessRecords,
                data.RunReviews,
                persona,
                baseline,
                effectiveProvider,
                strategy,
                options,
                progressLogger).GetAwaiter().GetResult();
            results.Add(runResult);
        }

        var comparison = ClosedLoopCoachSimulator.BuildComparisonReport(
            slug,
            effectiveProvider,
            startDate,
            horizonDays,
            seed,
            baseline,
            results);

        string? writtenReportPath = null;
        if (!parsed.DryRun && !string.IsNullOrWhiteSpace(parsed.OutputDir))
        {
            (writtenReportPath, _) = ClosedLoopReportWriter.WriteComparisonArtifacts(parsed.OutputDir, comparison);
        }

        var hasDefective = results.Any(r => r.Scorecard.TotalAuditFailures > 0);

        if (parsed.AsJson)
        {
            stdout.WriteLine(JsonSerializer.Serialize(comparison, JsonOptions));
            return hasDefective ? 1 : 0;
        }

        if (parsed.Markdown)
        {
            stdout.Write(ClosedLoopReportWriter.FormatComparisonMarkdown(comparison));
            return hasDefective ? 1 : 0;
        }

        WriteSimulateLoopText(stdout, comparison, writtenReportPath);
        return hasDefective ? 1 : 0;
    }

    private static DateOnly ResolveDefaultSimulationStartDate(AthleteWorkspaceData data)
    {
        DateOnly? latestAct = data.Activities.Count > 0
            ? data.Activities.Max(a => DateOnly.FromDateTime(a.StartDateLocal))
            : null;
        DateOnly? latestWell = data.WellnessRecords.Count > 0
            ? data.WellnessRecords.Max(w => w.Id)
            : null;

        if (latestAct.HasValue && latestWell.HasValue)
        {
            var max = latestAct.Value > latestWell.Value ? latestAct.Value : latestWell.Value;
            return max.AddDays(1);
        }

        if (latestAct.HasValue)
        {
            return latestAct.Value.AddDays(1);
        }

        if (latestWell.HasValue)
        {
            return latestWell.Value.AddDays(1);
        }

        return new DateOnly(2026, 12, 1);
    }

    private static void WriteSimulateLoopText(
        TextWriter stdout,
        ClosedLoopComparisonReport comparison,
        string? writtenReportPath)
    {
        var b = comparison.EmpiricalBaseline;
        stdout.WriteLine($"=== Closed-Loop Coach Simulation: {comparison.AthleteSlug} (provider={comparison.Provider}, start={comparison.StartDate:yyyy-MM-dd}, days={comparison.HorizonDays}, seed={comparison.Seed}, elapsed={comparison.TotalElapsedSeconds:F1}s) ===");
        stdout.WriteLine($"Empirical Baseline ({b.TrailingWeeksInspected}w <= {b.AsOfDate:yyyy-MM-dd}): {b.ObservedRunsPerWeekOverall:F1} runs/wk (target {b.TargetRunsPerWeek}), execProb={b.EmpiricalExecutionProbability * 100.0:F0}%, cleanZ2={b.ObservedZ1Z2CleanBaseRate * 100.0:F0}%, medianBase={b.MedianBaseDurationMinutes:F0}m, RHR={b.BaselineRestingHr} bpm");
        stdout.WriteLine();

        foreach (var run in comparison.Runs)
        {
            var sc = run.Scorecard;
            var done = run.DailyLogs.Count(d => d.ExecutedRunName is not null);
            var planned = run.DailyLogs.Count(d => d.PlannedWorkoutTitle is not null);
            stdout.WriteLine($"Persona: {run.Persona.Name} — {run.Persona.Title}");
            stdout.WriteLine($"  Coach Score: {sc.OverallScore}/100 [{sc.OverallVerdict.ToUpperInvariant()}] | Runs: {done}/{planned} | CTL: {sc.StartingCtl:F1} -> {sc.EndingCtl:F1} ({sc.CtlDelta:+0.0;-0.0;0.0}) | MinTSB: {sc.MinTsbObserved:+0.0;-0.0;0.0} | BuildStreak: {sc.ConsecutiveBuildWeeksPeak}w | Deloads: {sc.DeloadWeeksDetected} | LLM: {sc.TotalLlmCalls} ({sc.LlmCallsPerWeek:F1}/wk, 1stPass={sc.FirstAttemptPassRatePct:F0}%)");

            foreach (var dim in sc.Dimensions)
            {
                stdout.WriteLine($"    [{dim.Status.ToUpperInvariant(),-4} {dim.Score,3}] {dim.Code} {dim.Name,-36}: {dim.Summary}");
            }

            stdout.WriteLine("  Weekly Trajectory:");
            foreach (var w in run.WeeklySummaries)
            {
                var deloadTag = w.IsDeloadWeek ? " [DELOAD]" : string.Empty;
                var sickTag = w.SickDays > 0 ? $" [SICK:{w.SickDays}d]" : string.Empty;
                stdout.WriteLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"    {w.IsoWeek} | runs={w.CompletedRuns}/{w.PlannedSessions} (qual={w.CompletedQualityRuns}/{w.PlannedQualitySessions}, drift={w.CompromisedBaseRuns}) | longest={w.LongestActualRunMinutes}m/{w.LongestPlannedAerobicMinutes}m | TSS={w.ActualLoadTss,3:F0}/{w.PlannedLoadTss,3:F0} | CTL={w.EndingCtl,4:F1} TSB={w.EndingTsb,+5:F1} | llm={w.LlmCalls}{deloadTag}{sickTag}"));
            }

            stdout.WriteLine();
        }

        if (comparison.SynthesizedCoachFindings.Count > 0)
        {
            stdout.WriteLine("Synthesized Coach Findings & Actionable Improvements:");
            foreach (var f in comparison.SynthesizedCoachFindings)
            {
                stdout.WriteLine($"  - {f}");
            }
        }

        if (!string.IsNullOrWhiteSpace(writtenReportPath))
        {
            stdout.WriteLine($"Comparison Report written to: {writtenReportPath}");
        }
    }
}
