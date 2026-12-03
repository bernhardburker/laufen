using System.Text;
using System.Text.Json;
using Laufen.Domain;
using Laufen.Infrastructure;

namespace Laufen.Cli;

public static partial class LaufenCliRunner
{
    private static int ExecuteDashboard(
        ParsedCliArgs parsed,
        TextWriter stdout,
        TextWriter stderr,
        string? workingDirectory)
    {
        var layout = string.IsNullOrWhiteSpace(parsed.WorkspaceRoot)
            ? WorkspaceLayout.DiscoverFrom(workingDirectory)
            : WorkspaceLayout.FromRoot(parsed.WorkspaceRoot);
        var registry = AthleteDataRepository.LoadRegistry(layout);
        var slugs = AthleteDataRepository.ResolveTargetSlugs(registry, parsed.AthleteSlug, parsed.AllAthletes);
        var refDate = parsed.RefDate ?? DateOnly.FromDateTime(DateTime.Today);

        var results = new List<object>(slugs.Count);
        foreach (var slug in slugs)
        {
            var data = AthleteDataRepository.LoadAthleteData(layout, registry, slug);
            var resolvedStateDir = ResolveStateDirectory(parsed.StateDir, slug, parsed.AllAthletes);
            var compass = (resolvedStateDir is not null
                ? AutopilotStateStore.LoadBlockCompassFromDirectory(resolvedStateDir)
                : null) ?? AutopilotStateStore.LoadBlockCompass(layout, slug);
            var narrative = (resolvedStateDir is not null
                ? AutopilotStateStore.LoadNarrativeSummaryFromDirectory(resolvedStateDir)
                : null) ?? AutopilotStateStore.LoadNarrativeSummary(layout, slug);
            var stateTraces = resolvedStateDir is not null
                ? AutopilotStateStore.LoadDecisionTracesFromDirectory(resolvedStateDir, limit: 10)
                : [];
            var traces = stateTraces.Count > 0
                ? stateTraces
                : AutopilotStateStore.LoadDecisionTraces(layout, slug, limit: 10);
            var stateReviews = resolvedStateDir is not null
                ? AutopilotStateStore.LoadDotNetRunReviewsFromDirectory(resolvedStateDir)
                : new Dictionary<string, RunReviewRecord>(StringComparer.Ordinal);
            var dotnetReviews = stateReviews.Count > 0
                ? stateReviews
                : AutopilotStateStore.LoadDotNetRunReviews(layout, slug);
            var mergedLocks = ResolveMergedLockedDates(layout, slug, data, parsed.LockedDates);

            var effectiveReviews = AutopilotStateStore.MergeRunReviews(data.RunReviews, dotnetReviews);

            var snapshot = DashboardSnapshotBuilder.Build(
                slug,
                data.RegistryEntry.DashboardSlug,
                data.Profile,
                data.Activities,
                data.WellnessRecords,
                effectiveReviews,
                data.CalendarEvents,
                refDate,
                maxWeeks: parsed.MaxWeeks,
                currentCompass: compass,
                latestNarrative: narrative,
                recentTraces: traces,
                autoEventIds: parsed.AutoEventIds,
                userLockedDates: mergedLocks);

            var html = DashboardHtmlRenderer.Render(snapshot);
            var outputFile = !string.IsNullOrWhiteSpace(parsed.OutputPath) && !parsed.AllAthletes
                ? Path.GetFullPath(parsed.OutputPath)
                : Path.Combine(layout.RootDirectory, "dist-dotnet", data.RegistryEntry.DashboardSlug, "index.html");

            if (!parsed.DryRun)
            {
                var dir = Path.GetDirectoryName(outputFile);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
                File.WriteAllText(outputFile, html, utf8NoBom);

                if (string.IsNullOrWhiteSpace(parsed.OutputPath)
                    && string.Equals(slug, registry.DefaultAthlete, StringComparison.Ordinal))
                {
                    var rootIndex = Path.Combine(layout.RootDirectory, "dist-dotnet", "index.html");
                    File.WriteAllText(rootIndex, html, utf8NoBom);
                }
            }

            if (parsed.AsJson)
            {
                results.Add(new
                {
                    slug,
                    dryRun = parsed.DryRun,
                    outputFile,
                    htmlBytes = Encoding.UTF8.GetByteCount(html),
                    snapshot
                });
            }
            else
            {
                stdout.WriteLine($"=== .NET Dashboard: {slug} (ref={refDate:yyyy-MM-dd}, dryRun={parsed.DryRun}) ===");
                stdout.WriteLine($"Output: {outputFile} ({Encoding.UTF8.GetByteCount(html)} bytes, runs={snapshot.TotalRuns}, reviews={snapshot.RecentReviews.Count})");
            }
        }

        if (parsed.AsJson)
        {
            object payload = parsed.AllAthletes ? new { athletes = results } : results[0];
            stdout.WriteLine(JsonSerializer.Serialize(payload, JsonOptions));
        }

        _ = stderr;
        return 0;
    }

    private static string? ResolveStateDirectory(string? stateDir, string slug, bool allAthletes)
    {
        if (string.IsNullOrWhiteSpace(stateDir))
        {
            return null;
        }

        var full = Path.GetFullPath(stateDir);
        if (allAthletes)
        {
            return Path.Combine(full, slug);
        }

        string[] directArtifactNames =
        [
            "block_compass.json",
            "narrative_summary_dotnet.json",
            "decision_trace_dotnet.jsonl",
            "run_reviews_dotnet.json"
        ];
        foreach (var name in directArtifactNames)
        {
            if (File.Exists(Path.Combine(full, name)))
            {
                return full;
            }
        }

        var slugDir = Path.Combine(full, slug);
        return Directory.Exists(slugDir) ? slugDir : full;
    }
}
