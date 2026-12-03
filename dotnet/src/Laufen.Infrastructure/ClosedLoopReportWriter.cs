using System.Globalization;
using System.Text;
using System.Text.Json;
using Laufen.Domain;

namespace Laufen.Infrastructure;

/// <summary>
/// Formats single-persona and multi-persona closed-loop Coach Quality Scorecard reports (<c>report.md</c>, <c>comparison_report.md</c>, and JSON).
/// Never embeds local absolute filesystem paths.
/// </summary>
public static class ClosedLoopReportWriter
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static string FormatPersonaMarkdown(ClosedLoopRunResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        var sb = new StringBuilder();
        var sc = result.Scorecard;

        sb.Append("# Closed-Loop Coach Evaluation: `").Append(result.Persona.Name).AppendLine("`");
        sb.AppendLine();
        sb.Append("- **Persona:** ").AppendLine(result.Persona.Title);
        sb.Append("- **Athlete:** `").Append(result.AthleteSlug).AppendLine("`");
        sb.Append("- **Provider:** `").Append(result.Provider).AppendLine("`");
        sb.Append("- **Window:** `").Append(result.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
          .Append("` .. `").Append(result.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
          .Append("` (").Append(result.HorizonDays.ToString(CultureInfo.InvariantCulture)).AppendLine(" days)");
        sb.Append("- **Seed:** `").Append(result.Seed.ToString(CultureInfo.InvariantCulture)).AppendLine("`");
        sb.Append("- **Coach Quality Score:** **").Append(sc.OverallScore.ToString(CultureInfo.InvariantCulture))
          .Append("/100** (`").Append(sc.OverallVerdict).AppendLine("`)");
        sb.Append("- **CTL Trajectory:** `").Append(sc.StartingCtl.ToString("F1", CultureInfo.InvariantCulture))
          .Append("` -> `").Append(sc.EndingCtl.ToString("F1", CultureInfo.InvariantCulture))
          .Append("` (`").Append(sc.CtlDelta.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture))
          .Append("`), Min TSB `").Append(sc.MinTsbObserved.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture)).AppendLine("`");
        sb.Append("- **LLM Calls:** ").Append(sc.TotalLlmCalls.ToString(CultureInfo.InvariantCulture))
          .Append(" (").Append(sc.LlmCallsPerWeek.ToString("F1", CultureInfo.InvariantCulture))
          .Append("/week, 1st-attempt valid: ").Append(sc.FirstAttemptPassRatePct.ToString("F0", CultureInfo.InvariantCulture))
          .Append("%, elapsed: ").Append(result.TotalElapsedSeconds.ToString("F1", CultureInfo.InvariantCulture)).AppendLine("s)");
        sb.AppendLine();
        sb.Append("> ").AppendLine(result.Persona.Description);
        sb.AppendLine();

        sb.AppendLine("## Coach Quality Scorecard");
        sb.AppendLine();
        sb.AppendLine("| Code | Dimension | Status | Score | Summary |");
        sb.AppendLine("| :--- | :--- | :--- | ---: | :--- |");
        foreach (var dim in sc.Dimensions)
        {
            sb.Append("| `").Append(dim.Code).Append("` | ").Append(dim.Name)
              .Append(" | `").Append(dim.Status.ToUpperInvariant()).Append("` | ")
              .Append(dim.Score.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(dim.Summary.Replace('|', '/')).AppendLine(" |");
        }

        sb.AppendLine();
        if (sc.ActionableCoachImprovements.Count > 0)
        {
            sb.AppendLine("## Actionable Coach Improvements Identified");
            sb.AppendLine();
            foreach (var imp in sc.ActionableCoachImprovements)
            {
                sb.Append("- ").AppendLine(imp);
            }

            sb.AppendLine();
        }

        sb.AppendLine("## Weekly Progression & Load Summary");
        sb.AppendLine();
        sb.AppendLine("| Week | Planned | Completed | Missed | Quality (P/C) | Overpaced | Longest (P/C) | Load TSS (P/C) | End CTL | End TSB | Min TSB | Deload | LLM |");
        sb.AppendLine("| :--- | ---: | ---: | ---: | :---: | ---: | :---: | :---: | ---: | ---: | ---: | :---: | ---: |");
        foreach (var w in result.WeeklySummaries)
        {
            sb.Append("| `").Append(w.IsoWeek).Append("` | ")
              .Append(w.PlannedSessions.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.CompletedRuns.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.MissedSessions.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.PlannedQualitySessions.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(w.CompletedQualityRuns.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.CompromisedBaseRuns.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.LongestPlannedAerobicMinutes.ToString(CultureInfo.InvariantCulture)).Append("m/")
              .Append(w.LongestActualRunMinutes.ToString(CultureInfo.InvariantCulture)).Append("m | ")
              .Append(w.PlannedLoadTss.ToString("F0", CultureInfo.InvariantCulture)).Append('/')
              .Append(w.ActualLoadTss.ToString("F0", CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.EndingCtl.ToString("F1", CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.EndingTsb.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.MinTsb.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture)).Append(" | ")
              .Append(w.IsDeloadWeek ? "yes" : "-").Append(" | ")
              .Append(w.LlmCalls.ToString(CultureInfo.InvariantCulture)).AppendLine(" |");
        }

        sb.AppendLine();
        sb.AppendLine("## Daily Execution & Replanning Log");
        sb.AppendLine();
        sb.AppendLine("| Day | Date | Health | RHR | TSB | Planned | Outcome | Executed | Z1/Z2% | LLM |");
        sb.AppendLine("| ---: | :--- | :--- | ---: | ---: | :--- | :--- | :--- | ---: | ---: |");
        foreach (var d in result.DailyLogs)
        {
            var planned = d.PlannedWorkoutTitle is not null
                ? $"{d.PlannedWorkoutTitle} ({d.PlannedDurationMinutes ?? 0}m)"
                : "-";
            var exec = d.ExecutedRunName is not null
                ? $"{d.ExecutedDurationMinutes ?? 0}m ({d.ExecutedLoadTss ?? 0:F0} TSS)"
                : "-";
            var z12 = d.ExecutedZ1Z2Pct.HasValue
                ? string.Create(CultureInfo.InvariantCulture, $"{d.ExecutedZ1Z2Pct.Value:F0}%")
                : "-";

            sb.Append("| +").Append(d.DayOffset.ToString(CultureInfo.InvariantCulture))
              .Append(" | `").Append(d.Date.ToString("yyyy-MM-dd ddd", CultureInfo.InvariantCulture))
              .Append("` | `").Append(d.HealthStateEndOfDay)
              .Append("` | ").Append(d.RestingHr.ToString(CultureInfo.InvariantCulture))
              .Append(" | ").Append(d.Tsb.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture))
              .Append(" | ").Append(planned.Replace('|', '/'))
              .Append(" | `").Append(d.ExecutionOutcome)
              .Append("` | ").Append(exec.Replace('|', '/'))
              .Append(" | ").Append(z12)
              .Append(" | ").Append(d.LlmCallsToday.ToString(CultureInfo.InvariantCulture))
              .AppendLine(" |");
        }

        return sb.ToString();
    }

    public static string FormatComparisonMarkdown(ClosedLoopComparisonReport comparison)
    {
        ArgumentNullException.ThrowIfNull(comparison);

        var sb = new StringBuilder();
        var b = comparison.EmpiricalBaseline;

        sb.Append("# Closed-Loop Coach Comparison Report: `").Append(comparison.AthleteSlug).AppendLine("`");
        sb.AppendLine();
        sb.Append("- **Provider:** `").Append(comparison.Provider).AppendLine("`");
        sb.Append("- **Start Date:** `").Append(comparison.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).AppendLine("`");
        sb.Append("- **Horizon:** ").Append(comparison.HorizonDays.ToString(CultureInfo.InvariantCulture)).AppendLine(" days");
        sb.Append("- **Seed:** `").Append(comparison.Seed.ToString(CultureInfo.InvariantCulture)).AppendLine("`");
        sb.Append("- **Empirical Baseline (").Append(b.TrailingWeeksInspected.ToString(CultureInfo.InvariantCulture)).Append("w):** ")
          .Append(b.ObservedRunsPerWeekOverall.ToString("F1", CultureInfo.InvariantCulture)).Append(" runs/week overall (target ")
          .Append(b.TargetRunsPerWeek.ToString(CultureInfo.InvariantCulture)).Append("), clean Z1/Z2 rate ")
          .Append((b.ObservedZ1Z2CleanBaseRate * 100.0).ToString("F0", CultureInfo.InvariantCulture)).Append("%, median base ")
          .Append(b.MedianBaseDurationMinutes.ToString("F0", CultureInfo.InvariantCulture)).Append("m, RHR ")
          .Append(b.BaselineRestingHr.ToString(CultureInfo.InvariantCulture)).AppendLine(" bpm");
        sb.AppendLine();

        sb.AppendLine("## Side-by-Side Persona Outcomes");
        sb.AppendLine();
        sb.AppendLine("| Persona | Coach Score | Verdict | Runs (Done/Plan) | CTL Start -> End | Min TSB | Max Build Streak | Deloads | Audit Fails | LLM Calls |");
        sb.AppendLine("| :--- | ---: | :--- | :---: | :---: | ---: | ---: | ---: | ---: | ---: |");
        foreach (var r in comparison.Runs)
        {
            var sc = r.Scorecard;
            var done = r.DailyLogs.Count(d => d.ExecutedRunName is not null);
            var plan = r.DailyLogs.Count(d => d.PlannedWorkoutTitle is not null);
            sb.Append("| `").Append(r.Persona.Name).Append("` | **")
              .Append(sc.OverallScore.ToString(CultureInfo.InvariantCulture)).Append("/100** | `")
              .Append(sc.OverallVerdict).Append("` | ")
              .Append(done.ToString(CultureInfo.InvariantCulture)).Append('/').Append(plan.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(sc.StartingCtl.ToString("F1", CultureInfo.InvariantCulture)).Append(" -> ").Append(sc.EndingCtl.ToString("F1", CultureInfo.InvariantCulture))
              .Append(" (`").Append(sc.CtlDelta.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture)).Append("`) | ")
              .Append(sc.MinTsbObserved.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture)).Append(" | ")
              .Append(sc.ConsecutiveBuildWeeksPeak.ToString(CultureInfo.InvariantCulture)).Append("w | ")
              .Append(sc.DeloadWeeksDetected.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(sc.TotalAuditFailures.ToString(CultureInfo.InvariantCulture)).Append(" | ")
              .Append(sc.TotalLlmCalls.ToString(CultureInfo.InvariantCulture)).AppendLine(" |");
        }

        sb.AppendLine();
        sb.AppendLine("## Synthesized Coach Findings & Improvement Levers");
        sb.AppendLine();
        if (comparison.SynthesizedCoachFindings.Count == 0)
        {
            sb.AppendLine("- All Coach Quality dimensions passed across every simulated persona.");
        }
        else
        {
            foreach (var item in comparison.SynthesizedCoachFindings)
            {
                sb.Append("- ").AppendLine(item);
            }
        }

        return sb.ToString();
    }

    public static (string ComparisonReportPath, string ComparisonJsonPath) WriteComparisonArtifacts(
        string outputDirectory,
        ClosedLoopComparisonReport comparison)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);
        ArgumentNullException.ThrowIfNull(comparison);

        Directory.CreateDirectory(outputDirectory);

        foreach (var run in comparison.Runs)
        {
            var personaDir = Path.Combine(outputDirectory, run.Persona.Name);
            Directory.CreateDirectory(personaDir);
            File.WriteAllText(Path.Combine(personaDir, "report.md"), FormatPersonaMarkdown(run), Utf8NoBom);
            File.WriteAllText(Path.Combine(personaDir, "timeline.json"), JsonSerializer.Serialize(run, JsonOptions) + "\n", Utf8NoBom);
        }

        var compMdPath = Path.Combine(outputDirectory, "comparison_report.md");
        var compJsonPath = Path.Combine(outputDirectory, "comparison.json");

        File.WriteAllText(compMdPath, FormatComparisonMarkdown(comparison), Utf8NoBom);
        File.WriteAllText(compJsonPath, JsonSerializer.Serialize(comparison, JsonOptions) + "\n", Utf8NoBom);

        return (compMdPath, compJsonPath);
    }
}
