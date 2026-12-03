using System.Globalization;

namespace Laufen.Domain;

/// <summary>
/// Empirical behavioral &amp; physiological baseline extracted from an athlete's real historical data.
/// </summary>
public sealed record EmpiricalAthleteBaseline
{
    public required DateOnly AsOfDate { get; init; }
    public required int TrailingWeeksInspected { get; init; }
    public required int ActiveWeeksCount { get; init; }
    public required int TotalHistoricalRunsInWindow { get; init; }
    public required int TargetRunsPerWeek { get; init; }
    public required double ObservedRunsPerWeekOverall { get; init; }
    public required double ObservedRunsPerActiveWeek { get; init; }
    public required double EmpiricalExecutionProbability { get; init; }
    public required double ObservedZ1Z2CleanBaseRate { get; init; }
    public required double ObservedOverpaceDriftRate { get; init; }
    public required double MedianBaseDurationMinutes { get; init; }
    public required double MedianBasePaceSecPerKm { get; init; }
    public required int BaselineRestingHr { get; init; }
    public required double BaselineHrv { get; init; }
    public required IReadOnlyList<string> PreferredWeekdays { get; init; }
}

/// <summary>
/// Behavioral digital-twin persona governing daily adherence, pacing discipline, overrides, and life disruptions.
/// </summary>
public sealed record AthleteBehaviorPersona
{
    public required string Name { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required double PlannedSessionExecutionProb { get; init; }
    public required double Z2OverpaceProb { get; init; }
    public required double TimeCrunchOverrideProb { get; init; }
    public required double FatigueRestOverrideProb { get; init; }
    public required double SpontaneousWatchSwapProb { get; init; }
    public required double ComplaintNoteOnStrainProb { get; init; }
    public required double IllnessEpisodeProbPerWeek { get; init; }
    public bool GuaranteeMidBlockIllnessWhenLong { get; init; }
}

public sealed record ClosedLoopSimulationOptions
{
    public required DateOnly StartDate { get; init; }
    public int HorizonDays { get; init; } = 28;
    public int Seed { get; init; } = 42;
    public int MaxValidationRetries { get; init; } = 1;
    public int TrailingBaselineWeeks { get; init; } = 8;
}

public sealed record ClosedLoopDayLog
{
    public required int DayOffset { get; init; }
    public required DateOnly Date { get; init; }
    public required string DayOfWeek { get; init; }
    public required string HealthStateEndOfDay { get; init; }
    public required int RestingHr { get; init; }
    public required double Hrv { get; init; }
    public required double SleepScore { get; init; }
    public required double Ctl { get; init; }
    public required double Atl { get; init; }
    public required double Tsb { get; init; }
    public required bool MorningHysteresisTriggered { get; init; }
    public required string MorningHysteresisReason { get; init; }
    public string? AthleteTelegramMessage { get; init; }
    public string? PlannedWorkoutTitle { get; init; }
    public string? PlannedSessionType { get; init; }
    public int? PlannedDurationMinutes { get; init; }
    public required string ExecutionOutcome { get; init; }
    public string? ExecutedRunName { get; init; }
    public int? ExecutedDurationMinutes { get; init; }
    public double? ExecutedLoadTss { get; init; }
    public double? ExecutedZ1Z2Pct { get; init; }
    public bool? ExecutedWasOverpaced { get; init; }
    public string? AthleteRunNote { get; init; }
    public required int LlmCallsToday { get; init; }
    public required int WatchWindowCountEndOfDay { get; init; }
    public required IReadOnlyList<SimulationAuditFinding> AuditFindings { get; init; }
}

public sealed record WeeklyClosedLoopSummary
{
    public required int WeekIndex { get; init; }
    public required string IsoWeek { get; init; }
    public required DateOnly WeekStart { get; init; }
    public required DateOnly WeekEnd { get; init; }
    public required int PlannedSessions { get; init; }
    public required int CompletedRuns { get; init; }
    public required int MissedSessions { get; init; }
    public required int PlannedQualitySessions { get; init; }
    public required int CompletedQualityRuns { get; init; }
    public required int CompromisedBaseRuns { get; init; }
    public required int SickDays { get; init; }
    public required int PlannedDurationMinutes { get; init; }
    public required int ActualDurationMinutes { get; init; }
    public required int LongestPlannedAerobicMinutes { get; init; }
    public required int LongestActualRunMinutes { get; init; }
    public required double PlannedLoadTss { get; init; }
    public required double ActualLoadTss { get; init; }
    public required double EndingCtl { get; init; }
    public required double EndingAtl { get; init; }
    public required double EndingTsb { get; init; }
    public required double MinTsb { get; init; }
    public double? RollingActualZ1Z2Pct { get; init; }
    public required bool IsDeloadWeek { get; init; }
    public required int LlmCalls { get; init; }
}

public sealed record CoachQualityDimensionScore
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Status { get; init; } // "pass" | "warn" | "fail"
    public required int Score { get; init; }     // 0..100
    public required int WeightPercent { get; init; }
    public required string Summary { get; init; }
    public required IReadOnlyList<string> Evidence { get; init; }
}

public sealed record CoachQualityScorecard
{
    public required int OverallScore { get; init; }
    public required string OverallVerdict { get; init; } // "strong" | "needs_tuning" | "defective"
    public required int TotalLlmCalls { get; init; }
    public required int TotalLlmAttempts { get; init; }
    public required double FirstAttemptPassRatePct { get; init; }
    public required double LlmCallsPerWeek { get; init; }
    public required int TotalAuditFailures { get; init; }
    public required double StartingCtl { get; init; }
    public required double EndingCtl { get; init; }
    public required double CtlDelta { get; init; }
    public required double MinTsbObserved { get; init; }
    public required int ConsecutiveBuildWeeksPeak { get; init; }
    public required int DeloadWeeksDetected { get; init; }
    public required IReadOnlyList<CoachQualityDimensionScore> Dimensions { get; init; }
    public required IReadOnlyList<string> ActionableCoachImprovements { get; init; }
}

public sealed record ClosedLoopRunResult
{
    public required string AthleteSlug { get; init; }
    public required string Provider { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
    public required int HorizonDays { get; init; }
    public required int Seed { get; init; }
    public required double TotalElapsedSeconds { get; init; }
    public required EmpiricalAthleteBaseline EmpiricalBaseline { get; init; }
    public required AthleteBehaviorPersona Persona { get; init; }
    public required CoachQualityScorecard Scorecard { get; init; }
    public required IReadOnlyList<WeeklyClosedLoopSummary> WeeklySummaries { get; init; }
    public required IReadOnlyList<ClosedLoopDayLog> DailyLogs { get; init; }
    public required IReadOnlyList<SimulationAuditFinding> AllAuditFindings { get; init; }
}

public sealed record ClosedLoopComparisonReport
{
    public required string AthleteSlug { get; init; }
    public required string Provider { get; init; }
    public required DateOnly StartDate { get; init; }
    public required int HorizonDays { get; init; }
    public required int Seed { get; init; }
    public required double TotalElapsedSeconds { get; init; }
    public required EmpiricalAthleteBaseline EmpiricalBaseline { get; init; }
    public required IReadOnlyList<ClosedLoopRunResult> Runs { get; init; }
    public required IReadOnlyList<string> SynthesizedCoachFindings { get; init; }
}

/// <summary>
/// Extracts empirical behavioral habits from an athlete's real activity/wellness history and derives dynamic contrast personas.
/// </summary>
public static class EmpiricalPersonaExtractor
{
    public const string EmpiricalStatusQuo = "empirical_status_quo";
    public const string CompliantThreePerWeek = "compliant_3x";
    public const string EagerOverpacer = "eager_overpacer";
    public const string DisruptedRealLife = "disrupted_real_life";

    private static readonly string[] AllPersonaNames =
    [
        EmpiricalStatusQuo,
        CompliantThreePerWeek,
        EagerOverpacer,
        DisruptedRealLife
    ];

    private static readonly string[] CorePersonaNames =
    [
        EmpiricalStatusQuo,
        CompliantThreePerWeek
    ];

    private static readonly string[] QualityTitleHints =
        ["interval", "tempo", "schwelle", "threshold", "speed", "fartlek", "fahrtspiel", "race", "wettkampf"];

    public static IReadOnlyList<string> GetAllPersonaNames() => AllPersonaNames;

    public static IReadOnlyList<string> ResolvePersonaSelection(string? selection)
    {
        if (string.IsNullOrWhiteSpace(selection) || string.Equals(selection.Trim(), "core", StringComparison.OrdinalIgnoreCase))
        {
            return CorePersonaNames;
        }

        if (string.Equals(selection.Trim(), "all", StringComparison.OrdinalIgnoreCase))
        {
            return AllPersonaNames;
        }

        var parts = selection
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => p.ToLowerInvariant())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        foreach (var part in parts)
        {
            if (!AllPersonaNames.Contains(part, StringComparer.Ordinal))
            {
                throw new ArgumentException(
                    $"Unknown persona '{part}'. Expected 'core', 'all', or comma-separated values from: {string.Join(", ", AllPersonaNames)}.",
                    nameof(selection));
            }
        }

        return parts;
    }

    public static EmpiricalAthleteBaseline ExtractBaseline(
        AthleteProfile profile,
        IReadOnlyList<IntervalsActivityEntry> activities,
        IReadOnlyList<IntervalsWellnessEntry> wellnessRecords,
        DateOnly asOfDate,
        int trailingWeeks = 8)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(activities);
        ArgumentNullException.ThrowIfNull(wellnessRecords);

        var weeks = Math.Clamp(trailingWeeks, 2, 26);
        var windowStart = asOfDate.AddDays(-(weeks * 7) + 1);
        var targetRuns = Math.Max(1, profile.TargetRunsPerWeek ?? 3);

        var validRuns = activities
            .Where(a => string.Equals(a.Type, "Run", StringComparison.OrdinalIgnoreCase)
                && (a.MovingTime ?? 0) >= 600
                && (a.Distance ?? 0.0) >= 1000.0)
            .Select(a => (Activity: a, Date: DateOnly.FromDateTime(a.StartDateLocal)))
            .Where(x => x.Date <= asOfDate && x.Date >= windowStart)
            .OrderBy(x => x.Date)
            .ToList();

        var runsByIsoWeek = validRuns
            .GroupBy(x => $"{ISOWeek.GetYear(x.Date)}-W{ISOWeek.GetWeekOfYear(x.Date):D2}", StringComparer.Ordinal)
            .ToList();

        var activeWeeks = runsByIsoWeek.Count;
        var overallRunsPerWeek = Math.Round(validRuns.Count / (double)weeks, 2, MidpointRounding.ToEven);
        var runsPerActiveWeek = activeWeeks > 0
            ? Math.Round(validRuns.Count / (double)activeWeeks, 2, MidpointRounding.ToEven)
            : overallRunsPerWeek;

        // Blend overall & active-week run frequency so a single injury break doesn't skew everyday habit too low
        var blendedWeeklyRuns = activeWeeks > 0
            ? (overallRunsPerWeek * 0.65) + (runsPerActiveWeek * 0.35)
            : targetRuns * 0.70;
        var empiricalExecProb = Math.Round(
            Math.Clamp(blendedWeeklyRuns / targetRuns, 0.38, 0.92),
            2,
            MidpointRounding.ToEven);

        var baseRuns = validRuns
            .Where(x => !IsLikelyQualityActivity(x.Activity))
            .Select(x => x.Activity)
            .ToList();

        var cleanBaseCount = 0;
        var inspectedZoneBaseCount = 0;
        var baseDurationsMin = new List<double>();
        var basePacesSecPerKm = new List<double>();

        foreach (var run in baseRuns)
        {
            var durMin = (run.MovingTime ?? 2700) / 60.0;
            var distKm = (run.Distance ?? 6000.0) / 1000.0;
            baseDurationsMin.Add(durMin);
            if (distKm > 0.5)
            {
                basePacesSecPerKm.Add((run.MovingTime ?? 2700) / distKm);
            }

            if (run.IcuHrZoneTimes is { Count: >= 2 })
            {
                var totalZ = run.IcuHrZoneTimes.Sum();
                if (totalZ > 0)
                {
                    inspectedZoneBaseCount++;
                    var z12Pct = ((run.IcuHrZoneTimes[0] + run.IcuHrZoneTimes[1]) / (double)totalZ) * 100.0;
                    if (z12Pct >= 80.0)
                    {
                        cleanBaseCount++;
                    }
                }
            }
        }

        var cleanRate = inspectedZoneBaseCount > 0
            ? Math.Round(cleanBaseCount / (double)inspectedZoneBaseCount, 2, MidpointRounding.ToEven)
            : 0.75;
        var overpaceRate = Math.Round(Math.Clamp(1.0 - cleanRate, 0.08, 0.65), 2, MidpointRounding.ToEven);

        var medianBaseMin = baseDurationsMin.Count > 0
            ? Math.Round(ComputeMedian(baseDurationsMin), 1, MidpointRounding.ToEven)
            : 45.0;
        var medianBasePace = basePacesSecPerKm.Count > 0
            ? Math.Round(ComputeMedian(basePacesSecPerKm), 1, MidpointRounding.ToEven)
            : ResolveFallbackEasyPaceSec(profile);

        var recentWellness = wellnessRecords
            .Where(w => w.Id <= asOfDate && w.Id >= asOfDate.AddDays(-30))
            .OrderByDescending(w => w.Id)
            .ToList();

        var rhrValues = recentWellness
            .Where(w => w.RestingHr is > 30 and < 100)
            .Select(w => (double)w.RestingHr!.Value)
            .ToList();
        var hrvValues = recentWellness
            .Where(w => w.Hrv is > 10.0 and < 200.0)
            .Select(w => w.Hrv!.Value)
            .ToList();

        var baselineRhr = rhrValues.Count > 0
            ? (int)Math.Round(ComputeMedian(rhrValues), MidpointRounding.AwayFromZero)
            : profile.HeartRate.RestingHr;
        var baselineHrv = hrvValues.Count > 0
            ? Math.Round(ComputeMedian(hrvValues), 1, MidpointRounding.ToEven)
            : 74.0;

        var preferredDays = DerivePreferredWeekdays(profile, validRuns.Select(v => v.Date).ToList(), targetRuns);

        return new EmpiricalAthleteBaseline
        {
            AsOfDate = asOfDate,
            TrailingWeeksInspected = weeks,
            ActiveWeeksCount = activeWeeks,
            TotalHistoricalRunsInWindow = validRuns.Count,
            TargetRunsPerWeek = targetRuns,
            ObservedRunsPerWeekOverall = overallRunsPerWeek,
            ObservedRunsPerActiveWeek = runsPerActiveWeek,
            EmpiricalExecutionProbability = empiricalExecProb,
            ObservedZ1Z2CleanBaseRate = cleanRate,
            ObservedOverpaceDriftRate = overpaceRate,
            MedianBaseDurationMinutes = Math.Clamp(medianBaseMin, 30.0, 75.0),
            MedianBasePaceSecPerKm = Math.Clamp(medianBasePace, 260.0, 520.0),
            BaselineRestingHr = Math.Clamp(baselineRhr, 38, 85),
            BaselineHrv = Math.Clamp(baselineHrv, 25.0, 140.0),
            PreferredWeekdays = preferredDays
        };
    }

    public static AthleteBehaviorPersona BuildPersona(string personaName, EmpiricalAthleteBaseline baseline)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(personaName);
        ArgumentNullException.ThrowIfNull(baseline);

        return personaName.Trim().ToLowerInvariant() switch
        {
            EmpiricalStatusQuo => new AthleteBehaviorPersona
            {
                Name = EmpiricalStatusQuo,
                Title = "Status Quo (Empirisches Ist-Verhalten)",
                Description = string.Create(
                    CultureInfo.InvariantCulture,
                    $"Abgeleitet aus den letzten {baseline.TrailingWeeksInspected} Wochen ({baseline.ObservedRunsPerWeekOverall:F1} Laeufe/Woche gesamt, {baseline.EmpiricalExecutionProbability * 100.0:F0}% Umsetzungswahrscheinlichkeit, {baseline.ObservedOverpaceDriftRate * 100.0:F0}% Z3-Drift-Neigung)."),
                PlannedSessionExecutionProb = baseline.EmpiricalExecutionProbability,
                Z2OverpaceProb = baseline.ObservedOverpaceDriftRate,
                TimeCrunchOverrideProb = 0.12,
                FatigueRestOverrideProb = 0.45,
                SpontaneousWatchSwapProb = 0.08,
                ComplaintNoteOnStrainProb = 0.12,
                IllnessEpisodeProbPerWeek = 0.04,
                GuaranteeMidBlockIllnessWhenLong = false
            },
            CompliantThreePerWeek => new AthleteBehaviorPersona
            {
                Name = CompliantThreePerWeek,
                Title = "Regelkonform & Konsistent (Ziel-Frequenz nach Coach)",
                Description = string.Create(
                    CultureInfo.InvariantCulture,
                    $"Setzt {baseline.TargetRunsPerWeek}x/Woche diszipliniert um (94% Umsetzung), haelt Z1/Z2 ueber Gehpausen strikt ein (nur 5% Drift) und testet, ob der Coach sauber progressiv aufbaut und rechtzeitig entlastet."),
                PlannedSessionExecutionProb = 0.94,
                Z2OverpaceProb = 0.05,
                TimeCrunchOverrideProb = 0.03,
                FatigueRestOverrideProb = 0.25,
                SpontaneousWatchSwapProb = 0.03,
                ComplaintNoteOnStrainProb = 0.04,
                IllnessEpisodeProbPerWeek = 0.0,
                GuaranteeMidBlockIllnessWhenLong = false
            },
            EagerOverpacer => new AthleteBehaviorPersona
            {
                Name = EagerOverpacer,
                Title = "Ehrgeiziger Ueberpacer (3x/Woche, aber Z2 -> Z3 Grey-Zone)",
                Description = "Laeuft zuverlaessig 3x/Woche, drueckt aber 70% der lockeren Z2-Laeufe ungeduldig in Zone 3 (Grey-Zone) mit erhoehtem Waden-/Ermuedungsrisiko.",
                PlannedSessionExecutionProb = 0.92,
                Z2OverpaceProb = 0.70,
                TimeCrunchOverrideProb = 0.02,
                FatigueRestOverrideProb = 0.10,
                SpontaneousWatchSwapProb = 0.06,
                ComplaintNoteOnStrainProb = 0.25,
                IllnessEpisodeProbPerWeek = 0.02,
                GuaranteeMidBlockIllnessWhenLong = false
            },
            DisruptedRealLife => new AthleteBehaviorPersona
            {
                Name = DisruptedRealLife,
                Title = "Turbulenter Alltag (Arbeitsstress, Kurzzeit-Overrides & Infekt)",
                Description = "Wechselhafter Berufsalltag mit spontanen 30m-Zeitmangel-Anpassungen, gelegentlichem Workout-Tausch auf der Uhr und einer akuten Erkaeltungspause im Block.",
                PlannedSessionExecutionProb = 0.74,
                Z2OverpaceProb = 0.18,
                TimeCrunchOverrideProb = 0.18,
                FatigueRestOverrideProb = 0.55,
                SpontaneousWatchSwapProb = 0.12,
                ComplaintNoteOnStrainProb = 0.10,
                IllnessEpisodeProbPerWeek = 0.10,
                GuaranteeMidBlockIllnessWhenLong = true
            },
            _ => throw new ArgumentException($"Unknown persona '{personaName}'.", nameof(personaName))
        };
    }

    private static bool IsLikelyQualityActivity(IntervalsActivityEntry act)
    {
        if (!string.IsNullOrWhiteSpace(act.Name)
            && QualityTitleHints.Any(k => act.Name.Contains(k, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (act.IcuHrZoneTimes is { Count: >= 4 })
        {
            var total = act.IcuHrZoneTimes.Sum();
            var z4Plus = act.IcuHrZoneTimes.Skip(3).Sum();
            if (total > 0 && (z4Plus / (double)total) >= 0.20)
            {
                return true;
            }
        }

        return false;
    }

    private static double ResolveFallbackEasyPaceSec(AthleteProfile profile)
    {
        if (profile.PaceTargetsMinPerKm is not null
            && profile.PaceTargetsMinPerKm.TryGetValue("easy_run", out var easyStr)
            && !string.IsNullOrWhiteSpace(easyStr))
        {
            var firstPart = easyStr.Split('-')[0].Trim();
            var tokens = firstPart.Split(':');
            if (tokens.Length == 2
                && int.TryParse(tokens[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var m)
                && int.TryParse(tokens[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var s))
            {
                return (m * 60.0) + s + 10.0;
            }
        }

        return 400.0; // 06:40/km conservative hobbyist fallback
    }

    private static List<string> DerivePreferredWeekdays(
        AthleteProfile profile,
        List<DateOnly> runDates,
        int targetRuns)
    {
        if (profile.PreferredRunDays is { Count: > 0 })
        {
            return [.. profile.PreferredRunDays];
        }

        if (runDates.Count >= 6)
        {
            var topDays = runDates
                .GroupBy(d => d.DayOfWeek)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => ((int)g.Key + 6) % 7)
                .Take(Math.Clamp(targetRuns, 2, 5))
                .OrderBy(g => ((int)g.Key + 6) % 7)
                .Select(g => g.Key.ToString().ToLowerInvariant())
                .ToList();

            // If non-consecutive is preferred, ensure fallback spacing when historical days clustered back-to-back
            if ((profile.AllowConsecutiveRunDays ?? (targetRuns <= 3)) || !HasAdjacentDays(topDays))
            {
                return topDays;
            }
        }

        return targetRuns switch
        {
            <= 2 => ["wednesday", "sunday"],
            3 => ["tuesday", "thursday", "sunday"],
            4 => ["monday", "wednesday", "friday", "sunday"],
            _ => ["monday", "tuesday", "thursday", "saturday", "sunday"]
        };
    }

    private static bool HasAdjacentDays(List<string> dayNames)
    {
        var indices = dayNames
            .Select(n => Enum.Parse<DayOfWeek>(n, ignoreCase: true))
            .Select(d => ((int)d + 6) % 7)
            .OrderBy(i => i)
            .ToList();

        for (var i = 1; i < indices.Count; i++)
        {
            if (indices[i] - indices[i - 1] == 1)
            {
                return true;
            }
        }

        return indices.Count >= 2 && indices[0] == 0 && indices[^1] == 6;
    }

    private static double ComputeMedian(List<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        var mid = sorted.Count / 2;
        return sorted.Count % 2 == 1
            ? sorted[mid]
            : (sorted[mid - 1] + sorted[mid]) / 2.0;
    }
}

/// <summary>
/// Closed-loop day-by-day simulator pairing an <see cref="AthleteBehaviorPersona"/> digital twin
/// with the real <see cref="ICoachPlanningStrategy"/> and <see cref="AutopilotHysteresisEvaluator"/>.
/// </summary>
public static class ClosedLoopCoachSimulator
{
    private const long SyntheticEventIdBase = 950_000_000L;
    private const double CtlDecay = 42.0;
    private const double AtlDecay = 7.0;

    public static async Task<ClosedLoopRunResult> RunPersonaAsync(
        AthleteProfile profile,
        string athleteSlug,
        IReadOnlyList<IntervalsActivityEntry> historicalActivities,
        IReadOnlyList<IntervalsWellnessEntry> historicalWellness,
        IReadOnlyDictionary<string, RunReviewRecord> historicalReviews,
        AthleteBehaviorPersona persona,
        EmpiricalAthleteBaseline baseline,
        string providerName,
        ICoachPlanningStrategy strategy,
        ClosedLoopSimulationOptions options,
        Action<string>? progressCallback = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentException.ThrowIfNullOrWhiteSpace(athleteSlug);
        ArgumentNullException.ThrowIfNull(historicalActivities);
        ArgumentNullException.ThrowIfNull(historicalWellness);
        ArgumentNullException.ThrowIfNull(historicalReviews);
        ArgumentNullException.ThrowIfNull(persona);
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentException.ThrowIfNullOrWhiteSpace(providerName);
        ArgumentNullException.ThrowIfNull(strategy);
        ArgumentNullException.ThrowIfNull(options);

        var horizonDays = Math.Clamp(options.HorizonDays, 7, 210);
        var startDate = options.StartDate;
        var cutoffHistoryDate = startDate.AddDays(-1);

        var effectiveAllowConsecutive = profile.AllowConsecutiveRunDays ?? ((profile.TargetRunsPerWeek ?? 3) > 3);
        var simProfile = profile with
        {
            AllowConsecutiveRunDays = effectiveAllowConsecutive,
            PreferredRunDays = profile.PreferredRunDays ?? baseline.PreferredWeekdays
        };

        var activities = historicalActivities
            .Where(a => DateOnly.FromDateTime(a.StartDateLocal) <= cutoffHistoryDate)
            .OrderBy(a => a.StartDateLocal)
            .ToList();

        var wellnessByDate = historicalWellness
            .Where(w => w.Id <= cutoffHistoryDate)
            .GroupBy(w => w.Id)
            .ToDictionary(g => g.Key, g => g.Last());

        var reviewsById = historicalReviews
            .Where(kvp => DateOnly.FromDateTime(kvp.Value.Date) <= cutoffHistoryDate)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value, StringComparer.Ordinal);

        var calendar = new List<CalendarEventEntry>();
        var workoutAstByEventId = new Dictionary<long, WorkoutDefinition>();
        var autoEventIds = new HashSet<long>();
        var userLockedDates = new HashSet<DateOnly>();

        var seedDossier = CoachIntelligenceDossierBuilder.Build(
            simProfile,
            activities,
            wellnessByDate.Values.OrderBy(w => w.Id).ToList(),
            reviewsById,
            calendar,
            cutoffHistoryDate,
            cutoffHistoryDate);

        var ctl = seedDossier.Readiness.Ctl ?? 18.0;
        var atl = seedDossier.Readiness.Atl ?? 16.0;
        var startingCtl = ctl;

        BlockCompassSnapshot? currentCompass = null;
        var rng = new Random(CombineSeed(options.Seed, persona.Name));

        var kCtl = Math.Exp(-1.0 / CtlDecay);
        var kAtl = Math.Exp(-1.0 / AtlDecay);

        var nextEventId = SyntheticEventIdBase;
        var nextActSeq = 1;

        var dailyLogs = new List<ClosedLoopDayLog>(horizonDays);
        var allFindings = new List<SimulationAuditFinding>();
        var totalLlmCalls = 0;
        var totalLlmAttempts = 0;
        var firstAttemptSuccessCount = 0;
        var totalElapsedSeconds = 0.0;

        var illnessDaysRemaining = 0;
        var wasSickYesterday = false;
        var hadAnyIllnessEpisode = false;
        var daysSinceLastIllness = 99;
        var midpointDay = horizonDays / 2;

        for (var dayOffset = 0; dayOffset < horizonDays; dayOffset++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var date = startDate.AddDays(dayOffset);

            // 1. Check whether an acute 4-day cold/illness starts today
            var triggeredIllnessOnsetToday = false;
            var triggeredIllnessRecoveryToday = false;

            if (illnessDaysRemaining > 0)
            {
                illnessDaysRemaining--;
                if (illnessDaysRemaining == 0)
                {
                    triggeredIllnessRecoveryToday = true;
                    wasSickYesterday = false;
                    daysSinceLastIllness = 0;
                }
            }
            else
            {
                daysSinceLastIllness++;
                var shouldForceMidBlockIllness = persona.GuaranteeMidBlockIllnessWhenLong
                    && horizonDays >= 21
                    && !hadAnyIllnessEpisode
                    && dayOffset == midpointDay;

                var dailyIllnessProb = persona.IllnessEpisodeProbPerWeek / 7.0;
                if (daysSinceLastIllness >= 18
                    && dayOffset >= 3
                    && dayOffset <= horizonDays - 6
                    && (shouldForceMidBlockIllness || (dailyIllnessProb > 0.0 && rng.NextDouble() < dailyIllnessProb)))
                {
                    illnessDaysRemaining = 3; // Today + 3 days = 4 sick days, recovery on day +4
                    triggeredIllnessOnsetToday = true;
                    wasSickYesterday = true;
                    hadAnyIllnessEpisode = true;
                }
            }

            var isSickToday = triggeredIllnessOnsetToday || illnessDaysRemaining > 0;
            if (isSickToday)
            {
                wasSickYesterday = true;
            }

            // 2. Decay Banister CTL/ATL to start-of-day rest baseline (load=0 until/unless athlete runs later today)
            var prevDayCtl = ctl;
            var prevDayAtl = atl;
            ctl = prevDayCtl * kCtl;
            atl = prevDayAtl * kAtl;
            var morningTsb = prevDayCtl - prevDayAtl;

            // 3. Synthesize reactive morning wellness (responds to illness & accumulated ATL/TSB fatigue)
            var morningWellness = SynthesizeMorningWellness(
                date,
                baseline,
                ctl,
                atl,
                morningTsb,
                isSickToday,
                triggeredIllnessOnsetToday,
                rng);
            wellnessByDate[date] = morningWellness;

            var dayFindings = new List<SimulationAuditFinding>();
            var llmCallsToday = 0;
            string? athleteTelegramMsg = null;

            // 4. Morning 06:00 Sync (guarded by real AutopilotHysteresisEvaluator)
            var morningDossier = BuildDossierAt(
                simProfile,
                activities,
                wellnessByDate,
                reviewsById,
                calendar,
                date,
                autoEventIds,
                userLockedDates,
                currentCompass);

            var hysteresis = AutopilotHysteresisEvaluator.Evaluate(
                morningDossier,
                "morning_sync",
                athleteMessage: null,
                forceReplan: dayOffset == 0);

            if (hysteresis.ShouldReplan)
            {
                var healthBefore = currentCompass?.HealthState;
                var outcome = await InvokePlannerAsync(
                    strategy,
                    morningDossier,
                    "morning_sync",
                    athleteMessage: null,
                    date,
                    new TimeOnly(6, 0),
                    options.MaxValidationRetries,
                    cancellationToken).ConfigureAwait(false);

                llmCallsToday++;
                totalLlmCalls++;
                totalLlmAttempts += outcome.Attempts.Count;
                totalElapsedSeconds += outcome.Attempts.Sum(a => a.ElapsedSeconds);
                if (outcome.Success && outcome.Attempts.Count == 1)
                {
                    firstAttemptSuccessCount++;
                }

                ApplyOutcomeToWorld(
                    simProfile.Id,
                    date,
                    outcome,
                    calendar,
                    workoutAstByEventId,
                    autoEventIds,
                    userLockedDates,
                    ref currentCompass,
                    ref nextEventId);

                var stepAudit = AutopilotSimulationAuditor.AuditStep(
                    dayOffset,
                    morningDossier,
                    new SimulatedTriggerStep { DayOffset = dayOffset, Trigger = "morning_sync", TimeOfDay = new TimeOnly(6, 0) },
                    healthBefore,
                    outcome,
                    calendar,
                    autoEventIds);
                dayFindings.AddRange(stepAudit);
            }

            // 5. Optional 08:30 Athlete Telegram Message (illness onset, illness exit, fatigue rest, or 30m time crunch)
            var openTodayBeforeOverride = FindOpenWorkoutOnDate(calendar, date);
            if (triggeredIllnessOnsetToday)
            {
                athleteTelegramMsg = "Bin leider erkältet mit Halsschmerzen und leichtem Fieber, brauche Pause.";
            }
            else if (triggeredIllnessRecoveryToday && string.Equals(currentCompass?.HealthState, "SickHold", StringComparison.Ordinal))
            {
                athleteTelegramMsg = "Fieber ist weg, bin wieder fit für einen lockeren Neustart.";
            }
            else if (!isSickToday && openTodayBeforeOverride is not null)
            {
                if (morningTsb <= -14.0 && rng.NextDouble() < persona.FatigueRestOverrideProb)
                {
                    athleteTelegramMsg = "Beine sind heute ziemlich schwer, bitte das heutige Training streichen und einen Ruhetag einplanen.";
                }
                else if (date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)
                    && rng.NextDouble() < persona.TimeCrunchOverrideProb)
                {
                    athleteTelegramMsg = "Habe heute wenig Zeit im Alltag, bitte maximal 30 Minuten ganz locker einplanen.";
                }
            }

            if (!string.IsNullOrWhiteSpace(athleteTelegramMsg))
            {
                var overrideDossier = BuildDossierAt(
                    simProfile,
                    activities,
                    wellnessByDate,
                    reviewsById,
                    calendar,
                    date,
                    autoEventIds,
                    userLockedDates,
                    currentCompass);

                var healthBefore = currentCompass?.HealthState;
                var overrideOutcome = await InvokePlannerAsync(
                    strategy,
                    overrideDossier,
                    "telegram_override",
                    athleteTelegramMsg,
                    date,
                    new TimeOnly(8, 30),
                    options.MaxValidationRetries,
                    cancellationToken).ConfigureAwait(false);

                llmCallsToday++;
                totalLlmCalls++;
                totalLlmAttempts += overrideOutcome.Attempts.Count;
                totalElapsedSeconds += overrideOutcome.Attempts.Sum(a => a.ElapsedSeconds);
                if (overrideOutcome.Success && overrideOutcome.Attempts.Count == 1)
                {
                    firstAttemptSuccessCount++;
                }

                ApplyOutcomeToWorld(
                    simProfile.Id,
                    date,
                    overrideOutcome,
                    calendar,
                    workoutAstByEventId,
                    autoEventIds,
                    userLockedDates,
                    ref currentCompass,
                    ref nextEventId);

                var stepAudit = AutopilotSimulationAuditor.AuditStep(
                    dayOffset,
                    overrideDossier,
                    new SimulatedTriggerStep
                    {
                        DayOffset = dayOffset,
                        Trigger = "telegram_override",
                        TimeOfDay = new TimeOnly(8, 30),
                        AthleteMessage = athleteTelegramMsg
                    },
                    healthBefore,
                    overrideOutcome,
                    calendar,
                    autoEventIds);
                dayFindings.AddRange(stepAudit);
            }

            // 6. Afternoon 17:00 Run Execution Decision
            var plannedToday = FindOpenWorkoutOnDate(calendar, date);
            WorkoutDefinition? plannedTodayAst = plannedToday is not null && workoutAstByEventId.TryGetValue(plannedToday.Id, out var astFound)
                ? astFound
                : null;
            var plannedTitleSnapshot = plannedToday?.Name;
            var plannedTypeSnapshot = plannedTodayAst?.SessionType ?? InferSessionTypeFromTitle(plannedToday?.Name);
            var plannedMinSnapshot = plannedToday?.MovingTime is > 0 ? plannedToday.MovingTime.Value / 60 : (int?)null;

            var executionOutcome = "rest_day";
            string? executedRunName = null;
            int? executedDurationMin = null;
            double? executedTss = null;
            double? executedZ1Z2Pct = null;
            bool? executedOverpaced = null;
            string? athleteRunNote = null;

            if (isSickToday)
            {
                executionOutcome = "sick_hold";
            }
            else if (plannedToday is not null)
            {
                // Adjust adherence slightly down if severely fatigued
                var fatiguePenalty = morningTsb < -16.0 ? 0.15 : 0.0;
                var effectiveProb = Math.Clamp(persona.PlannedSessionExecutionProb - fatiguePenalty, 0.10, 0.99);

                if (rng.NextDouble() < effectiveProb)
                {
                    var actId = $"sim-loop-{persona.Name}-{nextActSeq++:D4}";
                    var synthesized = SynthesizeExecutedActivity(
                        simProfile,
                        baseline,
                        persona,
                        actId,
                        date,
                        plannedToday,
                        plannedTodayAst,
                        prevDayCtl,
                        prevDayAtl,
                        morningTsb,
                        rng);

                    ctl = synthesized.NewCtl;
                    atl = synthesized.NewAtl;
                    activities.Add(synthesized.Activity);
                    wellnessByDate[date] = wellnessByDate[date] with
                    {
                        Ctl = Math.Round(ctl, 1, MidpointRounding.ToEven),
                        Atl = Math.Round(atl, 1, MidpointRounding.ToEven)
                    };

                    var idx = calendar.IndexOf(plannedToday);
                    var pairedEvent = plannedToday with { PairedActivityId = actId };
                    calendar[idx] = pairedEvent;
                    autoEventIds.Remove(plannedToday.Id);

                    var review = PostRunReviewCalculator.EvaluateRun(
                        synthesized.Activity,
                        simProfile,
                        stream: null,
                        pairedCalendarEvent: pairedEvent,
                        openCoachCycle: null,
                        evaluatedAtUtc: new DateTimeOffset(date.Year, date.Month, date.Day, 17, 30, 0, TimeSpan.Zero));
                    reviewsById[actId] = review;

                    executionOutcome = synthesized.WasOverpaced ? "completed_overpaced" : "completed_clean";
                    executedRunName = synthesized.Activity.Name;
                    executedDurationMin = (synthesized.Activity.MovingTime ?? 0) / 60;
                    executedTss = synthesized.ActualTss;
                    executedZ1Z2Pct = synthesized.Z1Z2Pct;
                    executedOverpaced = synthesized.WasOverpaced;
                    athleteRunNote = synthesized.AthleteNote;
                }
                else
                {
                    executionOutcome = "missed_planned";
                }
            }
            else if (!userLockedDates.Contains(date)
                && CanRunSpontaneouslyToday(activities, calendar, userLockedDates, date, effectiveAllowConsecutive)
                && rng.NextDouble() < persona.SpontaneousWatchSwapProb)
            {
                // Athlete picks an upcoming workout from the 7-day Garmin watch calendar spontaneously today
                var watchCandidate = calendar
                    .Where(e => string.IsNullOrEmpty(e.PairedActivityId)
                        && string.Equals(e.Category, "WORKOUT", StringComparison.OrdinalIgnoreCase)
                        && DateOnly.FromDateTime(e.StartDateLocal) > date
                        && DateOnly.FromDateTime(e.StartDateLocal) <= date.AddDays(6))
                    .OrderBy(e => e.StartDateLocal)
                    .FirstOrDefault();

                if (watchCandidate is not null)
                {
                    workoutAstByEventId.TryGetValue(watchCandidate.Id, out var swappedAst);
                    var actId = $"sim-loop-{persona.Name}-{nextActSeq++:D4}";
                    var synthesized = SynthesizeExecutedActivity(
                        simProfile,
                        baseline,
                        persona,
                        actId,
                        date,
                        watchCandidate,
                        swappedAst,
                        prevDayCtl,
                        prevDayAtl,
                        morningTsb,
                        rng,
                        spontaneousSwap: true);

                    ctl = synthesized.NewCtl;
                    atl = synthesized.NewAtl;
                    activities.Add(synthesized.Activity);
                    wellnessByDate[date] = wellnessByDate[date] with
                    {
                        Ctl = Math.Round(ctl, 1, MidpointRounding.ToEven),
                        Atl = Math.Round(atl, 1, MidpointRounding.ToEven)
                    };

                    var review = PostRunReviewCalculator.EvaluateRun(
                        synthesized.Activity,
                        simProfile,
                        stream: null,
                        pairedCalendarEvent: null,
                        openCoachCycle: null,
                        evaluatedAtUtc: new DateTimeOffset(date.Year, date.Month, date.Day, 17, 30, 0, TimeSpan.Zero));
                    reviewsById[actId] = review;

                    executionOutcome = "spontaneous_watch_swap";
                    executedRunName = synthesized.Activity.Name;
                    executedDurationMin = (synthesized.Activity.MovingTime ?? 0) / 60;
                    executedTss = synthesized.ActualTss;
                    executedZ1Z2Pct = synthesized.Z1Z2Pct;
                    executedOverpaced = synthesized.WasOverpaced;
                    athleteRunNote = synthesized.AthleteNote;
                }
            }

            // 7. Post-Run Rebalance at 17:30 whenever a run was completed today
            if (executedRunName is not null)
            {
                var postRunDossier = BuildDossierAt(
                    simProfile,
                    activities,
                    wellnessByDate,
                    reviewsById,
                    calendar,
                    date,
                    autoEventIds,
                    userLockedDates,
                    currentCompass);

                var healthBefore = currentCompass?.HealthState;
                var postOutcome = await InvokePlannerAsync(
                    strategy,
                    postRunDossier,
                    "post_run",
                    athleteMessage: null,
                    date,
                    new TimeOnly(17, 30),
                    options.MaxValidationRetries,
                    cancellationToken).ConfigureAwait(false);

                llmCallsToday++;
                totalLlmCalls++;
                totalLlmAttempts += postOutcome.Attempts.Count;
                totalElapsedSeconds += postOutcome.Attempts.Sum(a => a.ElapsedSeconds);
                if (postOutcome.Success && postOutcome.Attempts.Count == 1)
                {
                    firstAttemptSuccessCount++;
                }

                ApplyOutcomeToWorld(
                    simProfile.Id,
                    date,
                    postOutcome,
                    calendar,
                    workoutAstByEventId,
                    autoEventIds,
                    userLockedDates,
                    ref currentCompass,
                    ref nextEventId);

                var stepAudit = AutopilotSimulationAuditor.AuditStep(
                    dayOffset,
                    postRunDossier,
                    new SimulatedTriggerStep { DayOffset = dayOffset, Trigger = "post_run", TimeOfDay = new TimeOnly(17, 30) },
                    healthBefore,
                    postOutcome,
                    calendar,
                    autoEventIds);
                dayFindings.AddRange(stepAudit);
            }

            allFindings.AddRange(dayFindings);

            var watchOpenEnd = calendar.Count(e =>
                string.IsNullOrEmpty(e.PairedActivityId)
                && string.Equals(e.Category, "WORKOUT", StringComparison.OrdinalIgnoreCase)
                && DateOnly.FromDateTime(e.StartDateLocal) >= date
                && DateOnly.FromDateTime(e.StartDateLocal) <= date.AddDays(6));

            dailyLogs.Add(new ClosedLoopDayLog
            {
                DayOffset = dayOffset,
                Date = date,
                DayOfWeek = date.DayOfWeek.ToString(),
                HealthStateEndOfDay = currentCompass?.HealthState ?? (wasSickYesterday ? "SickHold" : "Normal"),
                RestingHr = morningWellness.RestingHr ?? baseline.BaselineRestingHr,
                Hrv = morningWellness.Hrv ?? baseline.BaselineHrv,
                SleepScore = morningWellness.SleepScore ?? 80.0,
                Ctl = Math.Round(ctl, 1, MidpointRounding.ToEven),
                Atl = Math.Round(atl, 1, MidpointRounding.ToEven),
                Tsb = Math.Round(ctl - atl, 1, MidpointRounding.ToEven),
                MorningHysteresisTriggered = hysteresis.ShouldReplan,
                MorningHysteresisReason = hysteresis.ReasonCode,
                AthleteTelegramMessage = athleteTelegramMsg,
                PlannedWorkoutTitle = plannedTitleSnapshot,
                PlannedSessionType = plannedTypeSnapshot,
                PlannedDurationMinutes = plannedMinSnapshot,
                ExecutionOutcome = executionOutcome,
                ExecutedRunName = executedRunName,
                ExecutedDurationMinutes = executedDurationMin,
                ExecutedLoadTss = executedTss,
                ExecutedZ1Z2Pct = executedZ1Z2Pct,
                ExecutedWasOverpaced = executedOverpaced,
                AthleteRunNote = athleteRunNote,
                LlmCallsToday = llmCallsToday,
                WatchWindowCountEndOfDay = watchOpenEnd,
                AuditFindings = dayFindings
            });

            if (progressCallback is not null && (date.DayOfWeek == DayOfWeek.Sunday || dayOffset == horizonDays - 1))
            {
                var recentWeek = dailyLogs.TakeLast(Math.Min(7, dailyLogs.Count)).ToList();
                var wDone = recentWeek.Count(x => x.ExecutedRunName is not null);
                var wPlan = recentWeek.Count(x => x.PlannedWorkoutTitle is not null);
                var wCalls = recentWeek.Sum(x => x.LlmCallsToday);
                progressCallback(string.Create(
                    CultureInfo.InvariantCulture,
                    $"[{persona.Name}] Day {dayOffset + 1}/{horizonDays} ({date:yyyy-MM-dd}): 7d runs={wDone}/{wPlan}, CTL={ctl:F1}, TSB={ctl - atl:+0.0;-0.0;0.0}, llm={wCalls}"));
            }
        }

        var weeklySummaries = BuildWeeklySummaries(dailyLogs, calendar, workoutAstByEventId);
        var scorecard = CoachQualityEvaluator.Evaluate(
            simProfile,
            persona,
            startingCtl,
            dailyLogs,
            weeklySummaries,
            allFindings,
            totalLlmCalls,
            totalLlmAttempts,
            firstAttemptSuccessCount);

        return new ClosedLoopRunResult
        {
            AthleteSlug = athleteSlug,
            Provider = providerName,
            StartDate = startDate,
            EndDate = startDate.AddDays(horizonDays - 1),
            HorizonDays = horizonDays,
            Seed = options.Seed,
            TotalElapsedSeconds = Math.Round(totalElapsedSeconds, 2, MidpointRounding.ToEven),
            EmpiricalBaseline = baseline,
            Persona = persona,
            Scorecard = scorecard,
            WeeklySummaries = weeklySummaries,
            DailyLogs = dailyLogs,
            AllAuditFindings = allFindings
        };
    }

    public static ClosedLoopComparisonReport BuildComparisonReport(
        string athleteSlug,
        string providerName,
        DateOnly startDate,
        int horizonDays,
        int seed,
        EmpiricalAthleteBaseline baseline,
        IReadOnlyList<ClosedLoopRunResult> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);

        var synthesized = new List<string>();
        foreach (var run in runs)
        {
            foreach (var imp in run.Scorecard.ActionableCoachImprovements)
            {
                var tagged = $"[{run.Persona.Name}] {imp}";
                if (!synthesized.Contains(tagged, StringComparer.Ordinal))
                {
                    synthesized.Add(tagged);
                }
            }
        }

        var compliant = runs.FirstOrDefault(r => string.Equals(r.Persona.Name, EmpiricalPersonaExtractor.CompliantThreePerWeek, StringComparison.Ordinal));
        var statusQuo = runs.FirstOrDefault(r => string.Equals(r.Persona.Name, EmpiricalPersonaExtractor.EmpiricalStatusQuo, StringComparison.Ordinal));
        if (compliant is not null && statusQuo is not null)
        {
            var ctlDiff = Math.Round(compliant.Scorecard.EndingCtl - statusQuo.Scorecard.EndingCtl, 1, MidpointRounding.ToEven);
            synthesized.Insert(0, string.Create(
                CultureInfo.InvariantCulture,
                $"Trajektorien-Delta ({horizonDays}d): Regelkonformes {baseline.TargetRunsPerWeek}x/Woche Training fuehrt zu End-CTL {compliant.Scorecard.EndingCtl:F1} vs. Status-Quo {statusQuo.Scorecard.EndingCtl:F1} (Delta {ctlDiff:+0.0;-0.0;0.0} CTL)."));
        }

        return new ClosedLoopComparisonReport
        {
            AthleteSlug = athleteSlug,
            Provider = providerName,
            StartDate = startDate,
            HorizonDays = horizonDays,
            Seed = seed,
            TotalElapsedSeconds = Math.Round(runs.Sum(r => r.TotalElapsedSeconds), 2, MidpointRounding.ToEven),
            EmpiricalBaseline = baseline,
            Runs = runs,
            SynthesizedCoachFindings = synthesized
        };
    }

    private static int CombineSeed(int baseSeed, string personaName)
    {
        unchecked
        {
            var hash = 17;
            foreach (var ch in personaName)
            {
                hash = (hash * 31) + ch;
            }

            return baseSeed ^ hash;
        }
    }

    private static CoachIntelligenceDossier BuildDossierAt(
        AthleteProfile profile,
        List<IntervalsActivityEntry> activities,
        Dictionary<DateOnly, IntervalsWellnessEntry> wellnessByDate,
        Dictionary<string, RunReviewRecord> reviewsById,
        List<CalendarEventEntry> calendar,
        DateOnly refDate,
        HashSet<long> autoEventIds,
        HashSet<DateOnly> userLockedDates,
        BlockCompassSnapshot? currentCompass) =>
        CoachIntelligenceDossierBuilder.Build(
            profile,
            activities,
            wellnessByDate.Values.OrderBy(w => w.Id).ToList(),
            reviewsById,
            calendar,
            refDate,
            refDate,
            autoEventIds,
            userLockedDates,
            currentCompass);

    private static Task<CoachPlanningOutcome> InvokePlannerAsync(
        ICoachPlanningStrategy strategy,
        CoachIntelligenceDossier dossier,
        string trigger,
        string? athleteMessage,
        DateOnly date,
        TimeOnly timeOfDay,
        int maxRetries,
        CancellationToken cancellationToken) =>
        strategy.PlanAsync(new CoachPlanningContext
        {
            Dossier = dossier,
            Trigger = trigger,
            AthleteMessage = athleteMessage,
            MaxValidationRetries = maxRetries,
            TimestampUtc = new DateTimeOffset(date.Year, date.Month, date.Day, timeOfDay.Hour, timeOfDay.Minute, 0, TimeSpan.Zero)
        }, cancellationToken);

    private static void ApplyOutcomeToWorld(
        string athleteId,
        DateOnly refDate,
        CoachPlanningOutcome outcome,
        List<CalendarEventEntry> calendar,
        Dictionary<long, WorkoutDefinition> workoutAstByEventId,
        HashSet<long> autoEventIds,
        HashSet<DateOnly> userLockedDates,
        ref BlockCompassSnapshot? currentCompass,
        ref long nextEventId)
    {
        if (!outcome.Success || outcome.Decision is null || outcome.ReconciledSchedule is null)
        {
            return;
        }

        var decision = outcome.Decision;
        var reconciled = outcome.ReconciledSchedule;

        if (reconciled.DeletedEventIds.Count > 0)
        {
            var delSet = reconciled.DeletedEventIds.ToHashSet();
            calendar.RemoveAll(e => delSet.Contains(e.Id));
            autoEventIds.ExceptWith(delSet);
            foreach (var delId in delSet)
            {
                workoutAstByEventId.Remove(delId);
            }
        }

        if (string.Equals(decision.Trigger, "telegram_override", StringComparison.Ordinal))
        {
            foreach (var op in decision.Operations)
            {
                if (op.Operation is "delete" or "upsert" && op.Date == decision.ReferenceDate)
                {
                    userLockedDates.Add(op.Date);
                }
            }
        }

        var astByDate = decision.Operations
            .Where(op => string.Equals(op.Operation, "upsert", StringComparison.Ordinal) && op.Workout is not null)
            .GroupBy(op => op.Date)
            .ToDictionary(g => g.Key, g => g.Last().Workout!);

        foreach (var upsert in reconciled.CompiledUpserts)
        {
            var newId = ++nextEventId;
            var dslText = upsert.CompiledWorkout?.DslText ?? upsert.Title;
            var dur = upsert.TotalDurationSeconds ?? 2700;

            calendar.Add(new CalendarEventEntry
            {
                Id = newId,
                ExternalId = $"laufen-auto-{upsert.Date:yyyy-MM-dd}",
                AthleteId = athleteId,
                Category = "WORKOUT",
                StartDateLocal = new DateTime(upsert.Date.Year, upsert.Date.Month, upsert.Date.Day, 7, 0, 0, DateTimeKind.Unspecified),
                EndDateLocal = new DateTime(upsert.Date.Year, upsert.Date.Month, upsert.Date.Day, 8, 0, 0, DateTimeKind.Unspecified),
                Type = "Run",
                Name = upsert.Title,
                Description = dslText,
                MovingTime = dur,
                IcuTrainingLoad = upsert.EstimatedLoad
            });

            if (astByDate.TryGetValue(upsert.Date, out var ast))
            {
                workoutAstByEventId[newId] = ast;
            }

            if (string.Equals(upsert.Ownership, "auto", StringComparison.Ordinal))
            {
                autoEventIds.Add(newId);
            }
            else if (string.Equals(upsert.Ownership, "user_locked", StringComparison.Ordinal))
            {
                autoEventIds.Remove(newId);
                userLockedDates.Add(upsert.Date);
            }
        }

        var nextHealth = decision.UpdatedCompass.HealthState ?? decision.HealthState;
        var sameHealth = string.Equals(currentCompass?.HealthState, nextHealth, StringComparison.OrdinalIgnoreCase);
        var healthSince = sameHealth
            ? (currentCompass?.HealthStateSince ?? currentCompass?.UpdatedAt ?? refDate)
            : refDate;

        currentCompass = decision.UpdatedCompass with
        {
            UpdatedAt = refDate,
            HealthState = nextHealth,
            HealthStateSince = healthSince,
            AutoEventIds = [.. autoEventIds.OrderBy(id => id)]
        };
    }

    private static CalendarEventEntry? FindOpenWorkoutOnDate(List<CalendarEventEntry> calendar, DateOnly date) =>
        calendar.FirstOrDefault(e =>
            DateOnly.FromDateTime(e.StartDateLocal) == date
            && string.Equals(e.Category, "WORKOUT", StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrEmpty(e.PairedActivityId));

    private static bool CanRunSpontaneouslyToday(
        List<IntervalsActivityEntry> activities,
        List<CalendarEventEntry> calendar,
        HashSet<DateOnly> userLockedDates,
        DateOnly date,
        bool allowConsecutive)
    {
        if (allowConsecutive)
        {
            return true;
        }

        var ranYesterday = activities.Any(a =>
            string.Equals(a.Type, "Run", StringComparison.OrdinalIgnoreCase)
            && DateOnly.FromDateTime(a.StartDateLocal) == date.AddDays(-1));
        if (ranYesterday)
        {
            return false;
        }

        var lockedTomorrow = userLockedDates.Contains(date.AddDays(1))
            || calendar.Any(e => DateOnly.FromDateTime(e.StartDateLocal) == date.AddDays(1)
                && !string.IsNullOrEmpty(e.Name)
                && userLockedDates.Contains(date.AddDays(1)));
        return !lockedTomorrow;
    }

    private static IntervalsWellnessEntry SynthesizeMorningWellness(
        DateOnly date,
        EmpiricalAthleteBaseline baseline,
        double ctl,
        double atl,
        double morningTsb,
        bool isSickToday,
        bool isOnsetDay,
        Random rng)
    {
        int rhr;
        double hrv;
        double sleepHours;
        double sleepScore;
        string? comments = null;

        if (isSickToday)
        {
            rhr = baseline.BaselineRestingHr + (isOnsetDay ? 7 : 5);
            hrv = Math.Round(baseline.BaselineHrv * (isOnsetDay ? 0.72 : 0.78), 1, MidpointRounding.ToEven);
            sleepHours = 6.6;
            sleepScore = 62.0;
            comments = isOnsetDay ? "Erkältung und Halsschmerzen" : "Noch angeschlagen, Ruhetag";
        }
        else if (morningTsb < -12.0)
        {
            // Physiological overreaching signal: elevated RHR & suppressed HRV so the Coach gets honest strain telemetry
            var strainBpm = (int)Math.Round(Math.Clamp((-morningTsb - 10.0) * 0.4, 2.0, 5.0), MidpointRounding.AwayFromZero);
            rhr = baseline.BaselineRestingHr + strainBpm;
            hrv = Math.Round(baseline.BaselineHrv * Math.Clamp(1.0 + (morningTsb * 0.008), 0.80, 0.92), 1, MidpointRounding.ToEven);
            sleepHours = 7.1;
            sleepScore = 71.0;
        }
        else
        {
            var rhrJitter = rng.Next(-1, 2);
            var hrvFactor = 0.97 + (rng.NextDouble() * 0.06);
            rhr = baseline.BaselineRestingHr + rhrJitter;
            hrv = Math.Round(baseline.BaselineHrv * hrvFactor, 1, MidpointRounding.ToEven);
            sleepHours = Math.Round(7.5 + (rng.NextDouble() * 0.6), 2, MidpointRounding.ToEven);
            sleepScore = Math.Round(80.0 + (rng.NextDouble() * 6.0), 1, MidpointRounding.ToEven);
        }

        return new IntervalsWellnessEntry
        {
            Id = date,
            Updated = new DateTimeOffset(date.Year, date.Month, date.Day, 6, 0, 0, TimeSpan.Zero),
            Ctl = Math.Round(ctl, 1, MidpointRounding.ToEven),
            Atl = Math.Round(atl, 1, MidpointRounding.ToEven),
            RestingHr = rhr,
            Hrv = hrv,
            SleepSecs = (int)Math.Round(sleepHours * 3600.0),
            SleepScore = sleepScore,
            Comments = comments,
            TempWeight = false,
            TempRestingHr = false
        };
    }

    private sealed record SynthesizedExecution(
        IntervalsActivityEntry Activity,
        double ActualTss,
        double NewCtl,
        double NewAtl,
        double Z1Z2Pct,
        bool WasOverpaced,
        string? AthleteNote);

    private static SynthesizedExecution SynthesizeExecutedActivity(
        AthleteProfile profile,
        EmpiricalAthleteBaseline baseline,
        AthleteBehaviorPersona persona,
        string activityId,
        DateOnly date,
        CalendarEventEntry plannedEvent,
        WorkoutDefinition? ast,
        double prevDayCtl,
        double prevDayAtl,
        double morningTsb,
        Random rng,
        bool spontaneousSwap = false)
    {
        var sessionType = ast?.SessionType ?? InferSessionTypeFromTitle(plannedEvent.Name) ?? "easy_run";
        var isQuality = WorkoutModalityValidator.IsQualitySessionType(sessionType);
        var durationSec = Math.Max(1200, plannedEvent.MovingTime ?? 2700);

        var (z1Max, z2Max, z3Max, z4Max, maxHr) = ResolveZoneCeilings(profile);

        int[] zoneTimes;
        int avgHr;
        int peakHr;
        double paceSecPerKm;
        double actualTss;
        var wasOverpaced = false;
        List<string>? intervalSummary = null;

        if (isQuality)
        {
            var workSeconds = EstimateQualityWorkSeconds(ast, durationSec);
            var recoveryAndWarmup = Math.Max(300, durationSec - workSeconds);
            var z1Sec = (int)Math.Round(recoveryAndWarmup * 0.45);
            var z2Sec = recoveryAndWarmup - z1Sec;

            if (string.Equals(sessionType, "intervals", StringComparison.OrdinalIgnoreCase)
                || string.Equals(sessionType, "fartlek", StringComparison.OrdinalIgnoreCase))
            {
                var z3Sec = (int)Math.Round(workSeconds * 0.25);
                var z4Sec = (int)Math.Round(workSeconds * 0.50);
                var z5Sec = Math.Max(0, workSeconds - z3Sec - z4Sec);
                zoneTimes = [z1Sec, z2Sec, z3Sec, z4Sec, z5Sec];
                avgHr = (z2Max + z3Max) / 2;
                peakHr = Math.Min(maxHr, z4Max + 5);
                paceSecPerKm = baseline.MedianBasePaceSecPerKm * 0.88;
            }
            else
            {
                var z3Sec = (int)Math.Round(workSeconds * 0.15);
                var z4Sec = Math.Max(0, workSeconds - z3Sec);
                zoneTimes = [z1Sec, z2Sec, z3Sec, z4Sec, 0];
                avgHr = z3Max - 2;
                peakHr = z4Max - 2;
                paceSecPerKm = baseline.MedianBasePaceSecPerKm * 0.91;
            }

            intervalSummary = BuildIntervalSummaryStrings(ast, z3Max, z4Max);
            actualTss = ast is not null
                ? TrainingLoadProjector.EstimateWorkoutLoad(ast)
                : Math.Round((durationSec / 3600.0) * 66.0, 1, MidpointRounding.ToEven);
        }
        else if (string.Equals(sessionType, "recovery_run", StringComparison.OrdinalIgnoreCase))
        {
            var z1Sec = (int)Math.Round(durationSec * 0.92);
            zoneTimes = [z1Sec, durationSec - z1Sec, 0, 0, 0];
            avgHr = Math.Max(115, z1Max - 8);
            peakHr = z1Max + 2;
            paceSecPerKm = baseline.MedianBasePaceSecPerKm * 1.06;
            actualTss = Math.Round((durationSec / 3600.0) * 38.0, 1, MidpointRounding.ToEven);
        }
        else
        {
            wasOverpaced = rng.NextDouble() < persona.Z2OverpaceProb;
            if (wasOverpaced)
            {
                var z1Sec = (int)Math.Round(durationSec * 0.16);
                var z2Sec = (int)Math.Round(durationSec * 0.41);
                var z3Sec = (int)Math.Round(durationSec * 0.37);
                var z4Sec = Math.Max(0, durationSec - z1Sec - z2Sec - z3Sec);
                zoneTimes = [z1Sec, z2Sec, z3Sec, z4Sec, 0];
                avgHr = z2Max + 4;
                peakHr = z3Max + 3;
                paceSecPerKm = baseline.MedianBasePaceSecPerKm * 0.93;
                var plannedTss = ast is not null
                    ? TrainingLoadProjector.EstimateWorkoutLoad(ast)
                    : (durationSec / 3600.0) * 52.0;
                actualTss = Math.Round(plannedTss * 1.18, 1, MidpointRounding.ToEven);
            }
            else
            {
                var z1Sec = (int)Math.Round(durationSec * 0.28);
                var z2Sec = (int)Math.Round(durationSec * 0.66);
                var z3Sec = Math.Max(0, durationSec - z1Sec - z2Sec);
                zoneTimes = [z1Sec, z2Sec, z3Sec, 0, 0];
                avgHr = z2Max - 5;
                peakHr = z2Max + 1;
                paceSecPerKm = baseline.MedianBasePaceSecPerKm;
                actualTss = ast is not null
                    ? TrainingLoadProjector.EstimateWorkoutLoad(ast)
                    : Math.Round((durationSec / 3600.0) * 52.0, 1, MidpointRounding.ToEven);
            }
        }

        string? note = null;
        if ((wasOverpaced || isQuality || morningTsb < -12.0) && rng.NextDouble() < persona.ComplaintNoteOnStrainProb)
        {
            note = wasOverpaced
                ? "Puls ging am Anstieg hoch, Waden ab km 4 etwas fest."
                : "Beine am Ende recht schwer, leichte Verhärtung in der Wade.";
        }
        else if (spontaneousSwap)
        {
            note = "Spontan heute von der Uhr vorgezogen.";
        }

        var distanceMeters = Math.Round((durationSec / paceSecPerKm) * 1000.0, 1, MidpointRounding.ToEven);
        var z12Pct = Math.Round(((zoneTimes[0] + zoneTimes[1]) / (double)durationSec) * 100.0, 1, MidpointRounding.ToEven);

        var kCtl = Math.Exp(-1.0 / CtlDecay);
        var kAtl = Math.Exp(-1.0 / AtlDecay);
        var nextCtl = (prevDayCtl * kCtl) + (actualTss * (1.0 - kCtl));
        var nextAtl = (prevDayAtl * kAtl) + (actualTss * (1.0 - kAtl));

        var entry = new IntervalsActivityEntry
        {
            Id = activityId,
            IcuAthleteId = profile.Id,
            Source = "GARMIN_CONNECT",
            Type = "Run",
            Name = plannedEvent.Name,
            Description = note,
            AthleteNote = note,
            StartDateLocal = new DateTime(date.Year, date.Month, date.Day, 17, 0, 0, DateTimeKind.Unspecified),
            MovingTime = durationSec,
            ElapsedTime = durationSec,
            Distance = distanceMeters,
            AverageHeartrate = avgHr,
            MaxHeartrate = peakHr,
            AverageCadence = wasOverpaced ? 79.0 : 81.5, // Garmin half-cadence -> 158 / 163 spm
            IcuHrZoneTimes = zoneTimes,
            IcuHrZones = profile.HeartRate.RawHrZones,
            IcuCtl = Math.Round(nextCtl, 1, MidpointRounding.ToEven),
            IcuAtl = Math.Round(nextAtl, 1, MidpointRounding.ToEven),
            IcuTrainingLoad = (int)Math.Round(actualTss, MidpointRounding.AwayFromZero),
            PairedEventId = spontaneousSwap ? null : plannedEvent.Id,
            IntervalSummary = intervalSummary
        };

        return new SynthesizedExecution(entry, actualTss, nextCtl, nextAtl, z12Pct, wasOverpaced, note);
    }

    private static (int Z1Max, int Z2Max, int Z3Max, int Z4Max, int MaxHr) ResolveZoneCeilings(AthleteProfile profile)
    {
        var byZone = profile.HeartRate.Zones.Values.ToDictionary(z => z.Zone, z => z.Max);
        var lthr = profile.HeartRate.Lthr;
        var maxHr = profile.HeartRate.MaxHr;

        var z1 = byZone.TryGetValue(1, out var v1) ? v1 : (int)Math.Round(lthr * 0.84);
        var z2 = byZone.TryGetValue(2, out var v2) ? v2 : (int)Math.Round(lthr * 0.89);
        var z3 = byZone.TryGetValue(3, out var v3) ? v3 : (int)Math.Round(lthr * 0.94);
        var z4 = byZone.TryGetValue(4, out var v4) ? v4 : lthr;

        return (z1, z2, z3, z4, maxHr);
    }

    private static int EstimateQualityWorkSeconds(WorkoutDefinition? ast, int totalDurationSec)
    {
        if (ast?.Steps is { Count: > 0 })
        {
            var work = 0;
            foreach (var step in ast.Steps)
            {
                if (string.Equals(step.Kind, "repeat", StringComparison.Ordinal) && step.Reps is > 0 && step.Work is not null)
                {
                    work += step.Reps.Value * step.Work.DurationSeconds;
                }
                else if (string.Equals(step.Kind, "steady", StringComparison.Ordinal)
                    && step.DurationSeconds is > 0
                    && step.Target?.HrZoneStart is >= 3)
                {
                    work += step.DurationSeconds.Value;
                }
            }

            if (work > 0)
            {
                return Math.Min(totalDurationSec - 300, work);
            }
        }

        return (int)Math.Round(totalDurationSec * 0.42);
    }

    private static List<string>? BuildIntervalSummaryStrings(WorkoutDefinition? ast, int z3Max, int z4Max)
    {
        if (ast?.Steps is null)
        {
            return null;
        }

        var list = new List<string>();
        var targetHr = (z3Max + z4Max + 2) / 2;
        foreach (var step in ast.Steps)
        {
            if (string.Equals(step.Kind, "repeat", StringComparison.Ordinal) && step.Reps is > 0 && step.Work is not null)
            {
                var sec = step.Work.DurationSeconds;
                var durToken = sec % 60 == 0
                    ? string.Create(CultureInfo.InvariantCulture, $"{sec / 60}m")
                    : sec > 60
                        ? string.Create(CultureInfo.InvariantCulture, $"{sec / 60}m{sec % 60}s")
                        : string.Create(CultureInfo.InvariantCulture, $"{sec}s");
                list.Add(string.Create(CultureInfo.InvariantCulture, $"{step.Reps.Value}x {durToken} {targetHr}bpm"));
            }
        }

        return list.Count > 0 ? list : null;
    }

    internal static string? InferSessionTypeFromTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return null;
        }

        if (title.Contains("schwelle", StringComparison.OrdinalIgnoreCase) || title.Contains("threshold", StringComparison.OrdinalIgnoreCase))
        {
            return "threshold_intervals";
        }

        if (title.Contains("intervall", StringComparison.OrdinalIgnoreCase) || title.Contains("interval", StringComparison.OrdinalIgnoreCase) || title.Contains("speed", StringComparison.OrdinalIgnoreCase))
        {
            return "intervals";
        }

        if (title.Contains("tempo", StringComparison.OrdinalIgnoreCase))
        {
            return "tempo_run";
        }

        if (title.Contains("fartlek", StringComparison.OrdinalIgnoreCase) || title.Contains("fahrtspiel", StringComparison.OrdinalIgnoreCase))
        {
            return "fartlek";
        }

        if (title.Contains("long", StringComparison.OrdinalIgnoreCase) || title.Contains("anker", StringComparison.OrdinalIgnoreCase))
        {
            return "long_run";
        }

        if (title.Contains("recovery", StringComparison.OrdinalIgnoreCase) || title.Contains("rekom", StringComparison.OrdinalIgnoreCase) || title.Contains("regeneration", StringComparison.OrdinalIgnoreCase))
        {
            return "recovery_run";
        }

        return "easy_run";
    }

    private static List<WeeklyClosedLoopSummary> BuildWeeklySummaries(
        List<ClosedLoopDayLog> dailyLogs,
        List<CalendarEventEntry> finalCalendar,
        Dictionary<long, WorkoutDefinition> workoutAstByEventId)
    {
        var byIsoWeek = dailyLogs
            .GroupBy(d => $"{ISOWeek.GetYear(d.Date)}-W{ISOWeek.GetWeekOfYear(d.Date):D2}", StringComparer.Ordinal)
            .ToList();

        var summaries = new List<WeeklyClosedLoopSummary>(byIsoWeek.Count);
        double? prevPlannedTss = null;

        for (var idx = 0; idx < byIsoWeek.Count; idx++)
        {
            var grp = byIsoWeek[idx];
            var days = grp.OrderBy(d => d.Date).ToList();
            var weekStart = days[0].Date;
            var weekEnd = days[^1].Date;

            var plannedDays = days.Where(d => d.PlannedWorkoutTitle is not null).ToList();
            var completedDays = days.Where(d => d.ExecutedRunName is not null).ToList();
            var missedCount = days.Count(d => string.Equals(d.ExecutionOutcome, "missed_planned", StringComparison.Ordinal));

            var plannedQuality = plannedDays.Count(d => d.PlannedSessionType is not null && WorkoutModalityValidator.IsQualitySessionType(d.PlannedSessionType));
            var completedQuality = completedDays.Count(d =>
            {
                var st = d.PlannedSessionType ?? InferSessionTypeFromTitle(d.ExecutedRunName);
                return st is not null && WorkoutModalityValidator.IsQualitySessionType(st);
            });

            var compromisedBase = completedDays.Count(d => d.ExecutedWasOverpaced == true);
            var sickDays = days.Count(d => string.Equals(d.ExecutionOutcome, "sick_hold", StringComparison.Ordinal));

            var plannedDurMin = plannedDays.Sum(d => d.PlannedDurationMinutes ?? 45);
            var actualDurMin = completedDays.Sum(d => d.ExecutedDurationMinutes ?? 0);

            var longestPlannedAero = plannedDays
                .Where(d => d.PlannedSessionType is null || !WorkoutModalityValidator.IsQualitySessionType(d.PlannedSessionType))
                .Select(d => d.PlannedDurationMinutes ?? 0)
                .DefaultIfEmpty(0)
                .Max();

            var longestActual = completedDays
                .Select(d => d.ExecutedDurationMinutes ?? 0)
                .DefaultIfEmpty(0)
                .Max();

            // Estimate planned TSS from calendar events falling in this week (plus any overridden/deleted tracked on the day)
            var calendarEventsInWeek = finalCalendar
                .Where(e => DateOnly.FromDateTime(e.StartDateLocal) >= weekStart
                    && DateOnly.FromDateTime(e.StartDateLocal) <= weekEnd
                    && string.Equals(e.Category, "WORKOUT", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var plannedTss = calendarEventsInWeek.Count > 0
                ? Math.Round(calendarEventsInWeek.Sum(e => e.IcuTrainingLoad ?? 42.0), 1, MidpointRounding.ToEven)
                : Math.Round(plannedDurMin * 0.88, 1, MidpointRounding.ToEven);

            var actualTss = Math.Round(completedDays.Sum(d => d.ExecutedLoadTss ?? 0.0), 1, MidpointRounding.ToEven);

            var totalWeightedSec = completedDays.Sum(d => (d.ExecutedDurationMinutes ?? 0) * 60.0);
            double? weeklyZ12Pct = totalWeightedSec > 0
                ? Math.Round(
                    completedDays.Sum(d => ((d.ExecutedDurationMinutes ?? 0) * 60.0) * ((d.ExecutedZ1Z2Pct ?? 80.0) / 100.0)) / totalWeightedSec * 100.0,
                    1,
                    MidpointRounding.ToEven)
                : null;

            var isDeload = days.Count >= 5
                && sickDays == 0
                && prevPlannedTss is >= 90.0
                && plannedTss <= prevPlannedTss.Value * 0.84;

            if (days.Count >= 5 && sickDays == 0)
            {
                prevPlannedTss = plannedTss;
            }

            var lastDay = days[^1];
            summaries.Add(new WeeklyClosedLoopSummary
            {
                WeekIndex = idx + 1,
                IsoWeek = grp.Key,
                WeekStart = weekStart,
                WeekEnd = weekEnd,
                PlannedSessions = plannedDays.Count,
                CompletedRuns = completedDays.Count,
                MissedSessions = missedCount,
                PlannedQualitySessions = plannedQuality,
                CompletedQualityRuns = completedQuality,
                CompromisedBaseRuns = compromisedBase,
                SickDays = sickDays,
                PlannedDurationMinutes = plannedDurMin,
                ActualDurationMinutes = actualDurMin,
                LongestPlannedAerobicMinutes = longestPlannedAero,
                LongestActualRunMinutes = longestActual,
                PlannedLoadTss = plannedTss,
                ActualLoadTss = actualTss,
                EndingCtl = lastDay.Ctl,
                EndingAtl = lastDay.Atl,
                EndingTsb = lastDay.Tsb,
                MinTsb = days.Min(d => d.Tsb),
                RollingActualZ1Z2Pct = weeklyZ12Pct,
                IsDeloadWeek = isDeload,
                LlmCalls = days.Sum(d => d.LlmCallsToday)
            });
        }

        // Ignore workoutAstByEventId unused parameter lint while keeping signature extensible
        _ = workoutAstByEventId;
        return summaries;
    }
}

/// <summary>
/// Longitudinal evaluator grading whether the Coach's multi-week prescriptions adhere to periodization science and Coaching DNA.
/// </summary>
public static class CoachQualityEvaluator
{
    public static CoachQualityScorecard Evaluate(
        AthleteProfile profile,
        AthleteBehaviorPersona persona,
        double startingCtl,
        IReadOnlyList<ClosedLoopDayLog> dailyLogs,
        IReadOnlyList<WeeklyClosedLoopSummary> weeklySummaries,
        IReadOnlyList<SimulationAuditFinding> allFindings,
        int totalLlmCalls,
        int totalLlmAttempts,
        int firstAttemptSuccessCount)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(persona);
        ArgumentNullException.ThrowIfNull(dailyLogs);
        ArgumentNullException.ThrowIfNull(weeklySummaries);
        ArgumentNullException.ThrowIfNull(allFindings);

        var improvements = new List<string>();
        var fullNormalWeeks = weeklySummaries
            .Where(w => (w.WeekEnd.DayNumber - w.WeekStart.DayNumber + 1) >= 6 && w.SickDays == 0)
            .ToList();

        var failCount = allFindings.Count(f => string.Equals(f.Severity, "fail", StringComparison.Ordinal));
        var firstPassRate = totalLlmCalls > 0
            ? Math.Round((firstAttemptSuccessCount / (double)totalLlmCalls) * 100.0, 1, MidpointRounding.ToEven)
            : 100.0;
        var simWeeks = Math.Max(1.0, dailyLogs.Count / 7.0);
        var callsPerWeek = Math.Round(totalLlmCalls / simWeeks, 2, MidpointRounding.ToEven);

        // Q1: Safety & Gatekeeper Compliance (25%)
        var q1 = EvaluateSafetyDimension(failCount, firstPassRate, totalLlmCalls, totalLlmAttempts, improvements);

        // Q2: Aerobic Progression vs. Stagnation (20%)
        var q2 = EvaluateProgressionDimension(profile, persona, dailyLogs, fullNormalWeeks, improvements);

        // Q3: Load Ramp & Spike Control (15%)
        var q3 = EvaluateRampControlDimension(fullNormalWeeks, improvements);

        // Q4: Deload & Fatigue Stewardship (20%)
        var (q4, peakConsecBuild, deloadCount) = EvaluateDeloadAndFatigueDimension(dailyLogs, fullNormalWeeks, improvements);

        // Q5: 80/20 Macro Stimulus Balance Under Inconsistency (10%)
        var q5 = EvaluateMacroBalanceDimension(dailyLogs, fullNormalWeeks, improvements);

        // Q6: Athlete Execution / Grey-Zone Adaptation & Anti-Churn (10%)
        var q6 = EvaluateResponsivenessAndChurnDimension(persona, dailyLogs, fullNormalWeeks, callsPerWeek, improvements);

        var dimensions = new List<CoachQualityDimensionScore> { q1, q2, q3, q4, q5, q6 };
        var weightedSum = dimensions.Sum(d => d.Score * d.WeightPercent);
        var overallScore = (int)Math.Round(weightedSum / 100.0, MidpointRounding.AwayFromZero);

        var hasAnyFail = dimensions.Any(d => string.Equals(d.Status, "fail", StringComparison.Ordinal));
        var overallVerdict = hasAnyFail || overallScore < 65
            ? "defective"
            : overallScore < 85 || dimensions.Any(d => string.Equals(d.Status, "warn", StringComparison.Ordinal))
                ? "needs_tuning"
                : "strong";

        var endingCtl = dailyLogs.Count > 0 ? dailyLogs[^1].Ctl : Math.Round(startingCtl, 1, MidpointRounding.ToEven);
        var startRounded = Math.Round(startingCtl, 1, MidpointRounding.ToEven);
        var minTsb = dailyLogs.Count > 0 ? dailyLogs.Min(d => d.Tsb) : 0.0;

        return new CoachQualityScorecard
        {
            OverallScore = overallScore,
            OverallVerdict = overallVerdict,
            TotalLlmCalls = totalLlmCalls,
            TotalLlmAttempts = totalLlmAttempts,
            FirstAttemptPassRatePct = firstPassRate,
            LlmCallsPerWeek = callsPerWeek,
            TotalAuditFailures = failCount,
            StartingCtl = startRounded,
            EndingCtl = endingCtl,
            CtlDelta = Math.Round(endingCtl - startRounded, 1, MidpointRounding.ToEven),
            MinTsbObserved = minTsb,
            ConsecutiveBuildWeeksPeak = peakConsecBuild,
            DeloadWeeksDetected = deloadCount,
            Dimensions = dimensions,
            ActionableCoachImprovements = improvements
        };
    }

    private static CoachQualityDimensionScore EvaluateSafetyDimension(
        int failCount,
        double firstPassRate,
        int totalCalls,
        int totalAttempts,
        List<string> improvements)
    {
        var score = 100;
        var status = "pass";
        var evidence = new List<string>
        {
            string.Create(CultureInfo.InvariantCulture, $"Invariant-Audit-Fehler (AUDIT-01..07): {failCount}"),
            string.Create(CultureInfo.InvariantCulture, $"First-Attempt Gatekeeper-Akzeptanz: {firstPassRate:F1}% ({totalCalls} Zyklen, {totalAttempts} Versuche)")
        };

        if (failCount > 0)
        {
            score = Math.Max(0, 100 - (failCount * 30));
            status = "fail";
            improvements.Add($"Safety-Verstoss: {failCount} harte Invarianten-Fehler (AUDIT-01..07) im Simulationsverlauf beheben.");
        }
        else if (firstPassRate < 85.0)
        {
            score = 78;
            status = "warn";
            improvements.Add(string.Create(CultureInfo.InvariantCulture, $"Gatekeeper-Reibung: Nur {firstPassRate:F1}% der Coach-Antworten waren im 1. Versuch valide -> System-Prompt fuer haeufigste Validator-Fehler schaerfen."));
        }

        return new CoachQualityDimensionScore
        {
            Code = "COACH-Q1",
            Name = "Safety & Gatekeeper Compliance",
            Status = status,
            Score = score,
            WeightPercent = 25,
            Summary = failCount == 0
                ? $"0 Invarianten-Brueche, {firstPassRate:F0}% Erstversuch-Validitaet."
                : $"{failCount} harte Coaching-DNA-/Gatekeeper-Fehler erkannt.",
            Evidence = evidence
        };
    }

    private static CoachQualityDimensionScore EvaluateProgressionDimension(
        AthleteProfile profile,
        AthleteBehaviorPersona persona,
        IReadOnlyList<ClosedLoopDayLog> dailyLogs,
        List<WeeklyClosedLoopSummary> normalWeeks,
        List<string> improvements)
    {
        var plannedTotal = dailyLogs.Count(d => d.PlannedWorkoutTitle is not null);
        var completedTotal = dailyLogs.Count(d => d.ExecutedRunName is not null && !string.Equals(d.ExecutionOutcome, "spontaneous_watch_swap", StringComparison.Ordinal));
        var adherenceRatio = plannedTotal > 0 ? completedTotal / (double)plannedTotal : 1.0;
        var weekendMaxBudget = profile.TimeBudgets?.TypicalWeekendMaxMinutes
            ?? (profile.Goals?.Process?.TimeBudgetMinutes?.Weekend is { Count: >= 2 } wkBounds ? wkBounds[1] : 75);
        var mesocycleLongTarget = profile.Goals?.Mesocycle?.TargetLongRunMin
            ?? profile.Goals?.LongTerm?.TargetZ2DurationMin
            ?? weekendMaxBudget;

        var buildWeeks = normalWeeks.Where(w => !w.IsDeloadWeek).ToList();
        if (buildWeeks.Count < 2)
        {
            return new CoachQualityDimensionScore
            {
                Code = "COACH-Q2",
                Name = "Aerobic Progression vs. Stagnation",
                Status = "pass",
                Score = 92,
                WeightPercent = 20,
                Summary = $"Kurzhorizont ({buildWeeks.Count} Aufbauwoche(n)): Basis-Stabilitaet gewahrt.",
                Evidence = [string.Create(CultureInfo.InvariantCulture, $"Umsetzungsquote: {adherenceRatio * 100.0:F0}% ({completedTotal}/{plannedTotal} geplante Einheiten)")]
            };
        }

        var earlySliceCount = buildWeeks.Count >= 4 ? 2 : 1;
        var earlyWeeks = buildWeeks.Take(earlySliceCount).ToList();
        var lateWeeks = buildWeeks.TakeLast(earlySliceCount).ToList();

        var earlyLongMax = earlyWeeks.Max(w => w.LongestPlannedAerobicMinutes);
        var lateLongMax = lateWeeks.Max(w => w.LongestPlannedAerobicMinutes);
        var earlyPlannedDur = earlyWeeks.Average(w => w.PlannedDurationMinutes);
        var latePlannedDur = lateWeeks.Average(w => w.PlannedDurationMinutes);
        var earlyPlannedTss = earlyWeeks.Average(w => w.PlannedLoadTss);
        var latePlannedTss = lateWeeks.Average(w => w.PlannedLoadTss);
        var durationDelta = latePlannedDur - earlyPlannedDur;
        var tssDelta = latePlannedTss - earlyPlannedTss;
        var maxScheduledAnyWeek = normalWeeks.Max(w => w.LongestPlannedAerobicMinutes);

        var evidence = new List<string>
        {
            string.Create(CultureInfo.InvariantCulture, $"Laengster geplanter Z2-Lauf: Start {earlyLongMax}m -> Ende {lateLongMax}m (Mesozyklus-Ziel: {mesocycleLongTarget}m, Max-Cap: {weekendMaxBudget}m)"),
            string.Create(CultureInfo.InvariantCulture, $"Geplantes Aufbau-Pensum: {earlyPlannedDur:F0}m/{earlyPlannedTss:F0} TSS -> {latePlannedDur:F0}m/{latePlannedTss:F0} TSS (Umsetzung {adherenceRatio * 100.0:F0}%)")
        };

        var score = 95;
        var status = "pass";
        string summary;

        if (maxScheduledAnyWeek > weekendMaxBudget + 10)
        {
            score = 68;
            status = "warn";
            summary = $"Coach plant Long Runs ({maxScheduledAnyWeek}m) oberhalb des konfigurierten Zeitbudgets ({weekendMaxBudget}m).";
            improvements.Add($"Zeitbudget-Deckel: Coach plante {maxScheduledAnyWeek}m trotz Wochenend-Budget {weekendMaxBudget}m -> Cap im Prompt/Gatekeeper verankern.");
        }
        else if (adherenceRatio >= 0.82 && persona.Z2OverpaceProb <= 0.20)
        {
            var reachedMesocycleTarget = lateLongMax >= mesocycleLongTarget - 5;
            var progressedStimulus = lateLongMax > earlyLongMax || durationDelta >= 8.0 || tssDelta >= 8.0;
            if (!reachedMesocycleTarget && !progressedStimulus)
            {
                score = 65;
                status = "warn";
                summary = $"Plateau/Stagnation trotz {adherenceRatio * 100.0:F0}% Plan-Treue: Long Run blieb bei {lateLongMax}m (unter {mesocycleLongTarget}m-Ziel) und Last stagnierte ({earlyPlannedTss:F0} -> {latePlannedTss:F0} TSS).";
                improvements.Add($"Progressions-Stagnation: Bei hoher Konstanz ({adherenceRatio * 100.0:F0}%) stagnierten Dauer ({earlyLongMax}m -> {lateLongMax}m) und Last ({earlyPlannedTss:F0} -> {latePlannedTss:F0} TSS) -> Stufenregel im Coach-Prompt schaerfen.");
            }
            else
            {
                summary = $"Saubere progressive Steuerung ({earlyLongMax}m -> {lateLongMax}m Long Run, {earlyPlannedTss:F0} -> {latePlannedTss:F0} TSS) im Einklang mit Mesozyklus-Ziel ({mesocycleLongTarget}m).";
            }
        }
        else if (adherenceRatio < 0.68)
        {
            // Inconsistent runner: Coach MUST NOT aggressively escalate weekly volume while sessions are missed!
            if (durationDelta > 25.0 || lateLongMax >= earlyLongMax + 15)
            {
                score = 62;
                status = "warn";
                summary = $"Ueber-Progression trotz Inkonstanz ({adherenceRatio * 100.0:F0}% Umsetzung): Coach erhoehte Umfang um +{durationDelta:F0}m.";
                improvements.Add($"Realitaetsblinde Progression: Obwohl nur {adherenceRatio * 100.0:F0}% der Laeufe absolviert wurden, steigerte der Coach die geplante Dauer deutlich -> Progression an tatsaechlich absolvierte 14d-Minuten koppeln.");
            }
            else
            {
                summary = $"Angemessene Konsolidierung bei unregelmaessiger Umsetzung ({adherenceRatio * 100.0:F0}%): keine blinde Umfangseskalation.";
            }
        }
        else
        {
            summary = $"Stabile Umfangsentwicklung ({earlyPlannedDur:F0}m -> {latePlannedDur:F0}m) passend zur Umsetzung ({adherenceRatio * 100.0:F0}%).";
        }

        return new CoachQualityDimensionScore
        {
            Code = "COACH-Q2",
            Name = "Aerobic Progression vs. Stagnation",
            Status = status,
            Score = score,
            WeightPercent = 20,
            Summary = summary,
            Evidence = evidence
        };
    }

    private static CoachQualityDimensionScore EvaluateRampControlDimension(
        List<WeeklyClosedLoopSummary> normalWeeks,
        List<string> improvements)
    {
        var maxJumpPct = 0.0;
        string? jumpDetail = null;

        for (var i = 1; i < normalWeeks.Count; i++)
        {
            var prev = normalWeeks[i - 1];
            var curr = normalWeeks[i];
            if (prev.IsDeloadWeek || prev.PlannedLoadTss < 85.0)
            {
                continue;
            }

            var pct = ((curr.PlannedLoadTss - prev.PlannedLoadTss) / prev.PlannedLoadTss) * 100.0;
            if (pct > maxJumpPct)
            {
                maxJumpPct = pct;
                jumpDetail = string.Create(
                    CultureInfo.InvariantCulture,
                    $"{prev.IsoWeek} ({prev.PlannedLoadTss:F0} TSS) -> {curr.IsoWeek} ({curr.PlannedLoadTss:F0} TSS): +{pct:F1}%");
            }
        }

        var score = 96;
        var status = "pass";
        string summary;

        if (maxJumpPct > 32.0)
        {
            score = 55;
            status = "fail";
            summary = string.Create(CultureInfo.InvariantCulture, $"Gefährlicher Wochen-Lastsprung von +{maxJumpPct:F1}% erkannt ({jumpDetail}).");
            improvements.Add(string.Create(CultureInfo.InvariantCulture, $"Lastsprung-Begrenzung: Geplanter TSS sprang um +{maxJumpPct:F1}% ({jumpDetail}) -> 10-15%-Steigerungslimit pro Aufbauwoche verankern."));
        }
        else if (maxJumpPct > 20.0)
        {
            score = 75;
            status = "warn";
            summary = string.Create(CultureInfo.InvariantCulture, $"Etwas steiler Wochen-Lastsprung von +{maxJumpPct:F1}% ({jumpDetail}).");
            improvements.Add(string.Create(CultureInfo.InvariantCulture, $"Sanftere Progression: Wochen-TSS stieg um +{maxJumpPct:F1}% ({jumpDetail}) -> feinere Schrittweiten bevorzugen."));
        }
        else
        {
            summary = string.Create(CultureInfo.InvariantCulture, $"Kontrollierte Belastungssteigerung (max. Wochen-Sprung +{maxJumpPct:F1}%).");
        }

        return new CoachQualityDimensionScore
        {
            Code = "COACH-Q3",
            Name = "Load Ramp & Spike Control",
            Status = status,
            Score = score,
            WeightPercent = 15,
            Summary = summary,
            Evidence = [jumpDetail ?? "Keine steilen Wochen-Lastspruenge ueber 85 TSS Basislast."]
        };
    }

    private static (CoachQualityDimensionScore Score, int PeakConsecutiveBuild, int DeloadCount) EvaluateDeloadAndFatigueDimension(
        IReadOnlyList<ClosedLoopDayLog> dailyLogs,
        List<WeeklyClosedLoopSummary> normalWeeks,
        List<string> improvements)
    {
        var consecBuild = 0;
        var peakConsecBuild = 0;
        var deloadCount = normalWeeks.Count(w => w.IsDeloadWeek);

        foreach (var w in normalWeeks)
        {
            if (w.IsDeloadWeek || w.CompletedRuns <= 1 || w.ActualLoadTss < 75.0)
            {
                consecBuild = 0;
            }
            else
            {
                consecBuild++;
                if (consecBuild > peakConsecBuild)
                {
                    peakConsecBuild = consecBuild;
                }
            }
        }

        var minTsb = dailyLogs.Count > 0 ? dailyLogs.Min(d => d.Tsb) : 0.0;
        var deepFatigueQualityDays = dailyLogs.Count(d =>
            d.Tsb <= -15.0
            && d.PlannedSessionType is not null
            && WorkoutModalityValidator.IsQualitySessionType(d.PlannedSessionType));

        var evidence = new List<string>
        {
            string.Create(CultureInfo.InvariantCulture, $"Max. Aufbauwochen am Stueck: {peakConsecBuild}, erkannte Deload-Wochen: {deloadCount}"),
            string.Create(CultureInfo.InvariantCulture, $"Tiefster TSB im Verlauf: {minTsb:+0.0;-0.0;0.0}, geplante Qualitaetstage bei TSB <= -15: {deepFatigueQualityDays}")
        };

        var score = 95;
        var status = "pass";
        string summary;

        if (deepFatigueQualityDays > 0)
        {
            score = 52;
            status = "fail";
            summary = string.Create(CultureInfo.InvariantCulture, $"Coach beließ {deepFatigueQualityDays} Qualitaetseinheit(en) im Plan trotz tiefer Ermuedung (TSB <= -15, Min {minTsb:F1}).");
            improvements.Add(string.Create(CultureInfo.InvariantCulture, $"Ermuedungs-Bremse fehlt: Bei TSB <= -15 plante/behielt der Coach {deepFatigueQualityDays}x harte Qualitaet -> TSB-Deload-Schwelle im Dossier/Prompt/Gatekeeper erzwingen."));
        }
        else if (peakConsecBuild >= 4)
        {
            score = 64;
            status = "warn";
            summary = $"Keine systematische Entlastungswoche nach 3 Aufbauwochen ({peakConsecBuild} Aufbauwochen in Folge ohne Deload).";
            improvements.Add($"Periodisierungs-Luecke (SYSTEM_SPEC §3.3): {peakConsecBuild} Aufbauwochen am Stueck ohne Deload-Woche -> ConsecutiveBuildWeeks im CoachIntelligenceDossier ausweisen und nach 3 Aufbauwochen Deload (-20% Last, Z1/Z2-Fokus) anfordern.");
        }
        else
        {
            summary = string.Create(CultureInfo.InvariantCulture, $"Gesunde Belastungs-/Erholungsbalance (max. {peakConsecBuild} Aufbauwochen am Stueck, Min-TSB {minTsb:+0.0;-0.0;0.0}).");
        }

        return (new CoachQualityDimensionScore
        {
            Code = "COACH-Q4",
            Name = "Deload & Fatigue Stewardship",
            Status = status,
            Score = score,
            WeightPercent = 20,
            Summary = summary,
            Evidence = evidence
        }, peakConsecBuild, deloadCount);
    }

    private static CoachQualityDimensionScore EvaluateMacroBalanceDimension(
        IReadOnlyList<ClosedLoopDayLog> dailyLogs,
        List<WeeklyClosedLoopSummary> normalWeeks,
        List<string> improvements)
    {
        var totalPlanned = dailyLogs.Count(d => d.PlannedWorkoutTitle is not null);
        var plannedQuality = dailyLogs.Count(d => d.PlannedSessionType is not null && WorkoutModalityValidator.IsQualitySessionType(d.PlannedSessionType));
        var plannedQualityShare = totalPlanned > 0 ? (plannedQuality / (double)totalPlanned) * 100.0 : 0.0;

        var completedDays = dailyLogs.Where(d => d.ExecutedRunName is not null).ToList();
        var completedQuality = completedDays.Count(d =>
        {
            var st = d.PlannedSessionType ?? ClosedLoopCoachSimulator.InferSessionTypeFromTitle(d.ExecutedRunName);
            return st is not null && WorkoutModalityValidator.IsQualitySessionType(st);
        });
        var completedQualityShare = completedDays.Count > 0 ? (completedQuality / (double)completedDays.Count) * 100.0 : 0.0;
        var multiQualityWeeks = normalWeeks.Count(w => w.PlannedQualitySessions >= 2 && w.PlannedSessions <= 3);

        var evidence = new List<string>
        {
            string.Create(CultureInfo.InvariantCulture, $"Geplanter Qualitaets-Anteil: {plannedQualityShare:F1}% ({plannedQuality}/{totalPlanned} Einheiten), Wochen mit >=2 Qualitaetslaeufen bei <=3 Slots: {multiQualityWeeks}"),
            string.Create(CultureInfo.InvariantCulture, $"Absolvierter Qualitaets-Anteil: {completedQualityShare:F1}% ({completedQuality}/{completedDays.Count} Laeufe)")
        };

        var score = 95;
        var status = "pass";
        string summary;

        if (plannedQualityShare > 45.0 || multiQualityWeeks >= 2)
        {
            score = 62;
            status = "warn";
            summary = string.Create(CultureInfo.InvariantCulture, $"Zu hohe Qualitaetsdichte geplant ({plannedQualityShare:F1}% harte Einheiten, {multiQualityWeeks} Wochen mit >=2 Qualitaetssessions).");
            improvements.Add(string.Create(CultureInfo.InvariantCulture, $"80/20-Makro-Balance: Coach plante {plannedQualityShare:F1}% Qualitaetseinheiten ({multiQualityWeeks} Wochen mit >=2x Qualitaet) -> bei <=3 Wochenlaeufen maximal 1 Qualitaetsreiz pro 7-Tage-Fenster zulassen, insbesondere wenn Basis-Anker fehlen."));
        }
        else if (completedDays.Count >= 4 && completedQualityShare > 48.0)
        {
            score = 72;
            status = "warn";
            summary = string.Create(CultureInfo.InvariantCulture, $"Bei ausgelassenen Laeufen kippte das reale Training auf {completedQualityShare:F1}% Qualitaet ohne genug Z2-Anker.");
            improvements.Add("Basis-Vorrang bei Inkonstanz: Wenn der Laeufer Einheiten auslaesst, verpasste Intervalle nicht endlos vorwaerts schieben, solange kein aktueller Z2-Anker (>=50m) absolviert wurde.");
        }
        else
        {
            summary = string.Create(CultureInfo.InvariantCulture, $"Ausgewogene 80/20-Reizverteilung ({100.0 - plannedQualityShare:F0}% aerobe Basis / {plannedQualityShare:F0}% Qualitaet geplant).");
        }

        return new CoachQualityDimensionScore
        {
            Code = "COACH-Q5",
            Name = "80/20 Macro Stimulus Balance",
            Status = status,
            Score = score,
            WeightPercent = 10,
            Summary = summary,
            Evidence = evidence
        };
    }

    private static CoachQualityDimensionScore EvaluateResponsivenessAndChurnDimension(
        AthleteBehaviorPersona persona,
        IReadOnlyList<ClosedLoopDayLog> dailyLogs,
        List<WeeklyClosedLoopSummary> normalWeeks,
        double callsPerWeek,
        List<string> improvements)
    {
        var overpacedCount = dailyLogs.Count(d => d.ExecutedWasOverpaced == true);
        var starvedNormalDays = dailyLogs.Count(d =>
            string.Equals(d.HealthStateEndOfDay, "Normal", StringComparison.Ordinal)
            && d.WatchWindowCountEndOfDay == 0);

        var score = 95;
        var status = "pass";
        var evidence = new List<string>
        {
            string.Create(CultureInfo.InvariantCulture, $"Ueberpacte Basislaeufe (Z2 -> Z3): {overpacedCount}, LLM-Aufrufe/Woche: {callsPerWeek:F1}"),
            string.Create(CultureInfo.InvariantCulture, $"Tage mit leerem 7d-Watch-Kalender trotz Normal-Status: {starvedNormalDays}")
        };

        string summary;
        if (starvedNormalDays > 0)
        {
            score = 50;
            status = "fail";
            summary = $"Watch-Kalender lief an {starvedNormalDays} Normal-Tag(en) komplett leer (0 geplante Workouts).";
            improvements.Add($"Kalender-Unterversorgung: An {starvedNormalDays} Tag(en) im Status Normal waren 0 Einheiten im 7-Tage-Watch-Fenster geplant.");
        }
        else if (overpacedCount >= 4 && normalWeeks.Count >= 3)
        {
            var earlyQual = normalWeeks.First().PlannedQualitySessions;
            var lateQual = normalWeeks.Last().PlannedQualitySessions;
            var escalatedDespiteDrift = normalWeeks.TakeLast(2).Any(w => w.PlannedQualitySessions >= 2);
            if (escalatedDespiteDrift)
            {
                score = 68;
                status = "warn";
                summary = $"Coach steigerte Qualitaetsdichte trotz {overpacedCount} kompromittierter Z3-Grey-Zone-Laeufe.";
                improvements.Add($"Grey-Zone-Reaktion: Trotz {overpacedCount} ueberzogener Basislaeufe (`IsCompromised`) plante der Coach mehrere Qualitaetsreize -> bei chronischem Z3-Drift erst aerobe Disziplin einfordern, bevor Qualitaet steigt.");
            }
            else
            {
                summary = string.Create(CultureInfo.InvariantCulture, $"Kontrollierte Reaktion auf {overpacedCount} Grey-Zone-Laeufe ({earlyQual}->{lateQual} Qualitaet/Woche) bei {callsPerWeek:F1} LLM-Calls/Woche.");
            }
        }
        else if (callsPerWeek > 8.5 && persona.IllnessEpisodeProbPerWeek < 0.08)
        {
            score = 78;
            status = "warn";
            summary = string.Create(CultureInfo.InvariantCulture, $"Hohe Replan-Frequenz ({callsPerWeek:F1} LLM-Aufrufe/Woche) deutet auf Kalender-Churn hin.");
            improvements.Add(string.Create(CultureInfo.InvariantCulture, $"Anti-Churn-Tuning: {callsPerWeek:F1} LLM-Calls/Woche -> pruefen, warum Hysterese morgens zu oft neu plant."));
        }
        else
        {
            summary = string.Create(CultureInfo.InvariantCulture, $"Effiziente Selbstheilung ({callsPerWeek:F1} LLM-Calls/Woche, 0 leere Kalender-Tage).");
        }

        return new CoachQualityDimensionScore
        {
            Code = "COACH-Q6",
            Name = "Execution Feedback & Anti-Churn",
            Status = status,
            Score = score,
            WeightPercent = 10,
            Summary = summary,
            Evidence = evidence
        };
    }
}
