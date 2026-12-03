using System.Text.Json;
using Laufen.Cli;
using Laufen.Domain;
using Laufen.Infrastructure;
using NUnit.Framework;

namespace Laufen.Tests;

public class ClosedLoopSimulationTests
{
    private static WorkspaceLayout ResolveRepositoryLayout() =>
        WorkspaceLayout.DiscoverFrom(AppContext.BaseDirectory);

    [Test]
    public void EmpiricalPersonaExtractorDerivesRealisticBaselineAndContrastPersonasForBerni()
    {
        var layout = ResolveRepositoryLayout();
        var registry = AthleteDataRepository.LoadRegistry(layout);
        var data = AthleteDataRepository.LoadAthleteData(layout, registry, "berni");

        var baseline = EmpiricalPersonaExtractor.ExtractBaseline(
            data.Profile,
            data.Activities,
            data.WellnessRecords,
            new DateOnly(2026, 11, 25),
            trailingWeeks: 8);

        Assert.That(baseline.TargetRunsPerWeek, Is.EqualTo(3));
        Assert.That(baseline.TotalHistoricalRunsInWindow, Is.GreaterThan(0));
        Assert.That(baseline.EmpiricalExecutionProbability, Is.InRange(0.35, 0.95));
        Assert.That(baseline.MedianBaseDurationMinutes, Is.InRange(30.0, 75.0));
        Assert.That(baseline.BaselineRestingHr, Is.InRange(38, 85));

        var statusQuo = EmpiricalPersonaExtractor.BuildPersona(EmpiricalPersonaExtractor.EmpiricalStatusQuo, baseline);
        var compliant = EmpiricalPersonaExtractor.BuildPersona(EmpiricalPersonaExtractor.CompliantThreePerWeek, baseline);
        var overpacer = EmpiricalPersonaExtractor.BuildPersona(EmpiricalPersonaExtractor.EagerOverpacer, baseline);

        Assert.That(compliant.PlannedSessionExecutionProb, Is.GreaterThan(statusQuo.PlannedSessionExecutionProb));
        Assert.That(overpacer.Z2OverpaceProb, Is.GreaterThan(compliant.Z2OverpaceProb));
    }

    [Test]
    public async Task ClosedLoopSimulatorIsDeterministicBySeedAndComparesStatusQuoAgainstCompliant()
    {
        var layout = ResolveRepositoryLayout();
        var registry = AthleteDataRepository.LoadRegistry(layout);
        var data = AthleteDataRepository.LoadAthleteData(layout, registry, "berni");
        var startDate = new DateOnly(2026, 11, 26);

        var baseline = EmpiricalPersonaExtractor.ExtractBaseline(
            data.Profile,
            data.Activities,
            data.WellnessRecords,
            startDate.AddDays(-1));

        var strategy = new RollingAutopilotStrategy(new SimulationStubLlmClient());
        var options = new ClosedLoopSimulationOptions
        {
            StartDate = startDate,
            HorizonDays = 28,
            Seed = 12345
        };

        var compliantPersona = EmpiricalPersonaExtractor.BuildPersona(EmpiricalPersonaExtractor.CompliantThreePerWeek, baseline);
        var statusQuoPersona = EmpiricalPersonaExtractor.BuildPersona(EmpiricalPersonaExtractor.EmpiricalStatusQuo, baseline);

        var runA1 = await ClosedLoopCoachSimulator.RunPersonaAsync(
            data.Profile, "berni", data.Activities, data.WellnessRecords, data.RunReviews,
            compliantPersona, baseline, "stub", strategy, options);
        var runA2 = await ClosedLoopCoachSimulator.RunPersonaAsync(
            data.Profile, "berni", data.Activities, data.WellnessRecords, data.RunReviews,
            compliantPersona, baseline, "stub", strategy, options);
        var runStatusQuo = await ClosedLoopCoachSimulator.RunPersonaAsync(
            data.Profile, "berni", data.Activities, data.WellnessRecords, data.RunReviews,
            statusQuoPersona, baseline, "stub", strategy, options);

        // Exact seed reproducibility
        Assert.That(runA1.Scorecard.EndingCtl, Is.EqualTo(runA2.Scorecard.EndingCtl));
        Assert.That(runA1.DailyLogs.Count(d => d.ExecutedRunName is not null),
            Is.EqualTo(runA2.DailyLogs.Count(d => d.ExecutedRunName is not null)));

        // Zero hard Coaching DNA safety failures across 28 days
        Assert.That(runA1.Scorecard.TotalAuditFailures, Is.EqualTo(0));
        Assert.That(runStatusQuo.Scorecard.TotalAuditFailures, Is.EqualTo(0));

        // Compliant 3x/week achieves higher 4-week fitness (CTL) than inconsistent status quo
        Assert.That(runA1.Scorecard.EndingCtl, Is.GreaterThan(runStatusQuo.Scorecard.EndingCtl));

        // Anti-churn hysteresis skips redundant morning LLM calls on quiet days
        var skippedMorningDays = runA1.DailyLogs.Count(d => !d.MorningHysteresisTriggered);
        Assert.That(skippedMorningDays, Is.GreaterThan(5));
    }

    [Test]
    public async Task DisruptedRealLifePersonaHandlesMidBlockIllnessAndReEntryOverFourWeeks()
    {
        var layout = ResolveRepositoryLayout();
        var registry = AthleteDataRepository.LoadRegistry(layout);
        var data = AthleteDataRepository.LoadAthleteData(layout, registry, "berni");
        var startDate = new DateOnly(2026, 11, 26);

        var baseline = EmpiricalPersonaExtractor.ExtractBaseline(
            data.Profile, data.Activities, data.WellnessRecords, startDate.AddDays(-1));
        var disrupted = EmpiricalPersonaExtractor.BuildPersona(EmpiricalPersonaExtractor.DisruptedRealLife, baseline);
        var strategy = new RollingAutopilotStrategy(new SimulationStubLlmClient());

        var result = await ClosedLoopCoachSimulator.RunPersonaAsync(
            data.Profile, "berni", data.Activities, data.WellnessRecords, data.RunReviews,
            disrupted, baseline, "stub", strategy,
            new ClosedLoopSimulationOptions { StartDate = startDate, HorizonDays = 28, Seed = 77 });

        Assert.That(result.Scorecard.TotalAuditFailures, Is.EqualTo(0),
            string.Join("; ", result.AllAuditFindings.Select(f => $"{f.AuditCode}@Day+{f.DayOffset}: {f.Message}")));
        Assert.That(result.DailyLogs.Any(d => d.HealthStateEndOfDay == "SickHold"), Is.True);
        Assert.That(result.DailyLogs.Any(d => d.HealthStateEndOfDay == "ReEntry"), Is.True);
    }

    [Test]
    public async Task CoachQualityEvaluatorFlagsMissingDeloadAndStagnationOnSixWeekStaticStub()
    {
        var layout = ResolveRepositoryLayout();
        var registry = AthleteDataRepository.LoadRegistry(layout);
        var data = AthleteDataRepository.LoadAthleteData(layout, registry, "berni");
        var startDate = new DateOnly(2026, 12, 1);

        var baseline = EmpiricalPersonaExtractor.ExtractBaseline(
            data.Profile, data.Activities, data.WellnessRecords, startDate.AddDays(-1));
        var strictCompliant = new AthleteBehaviorPersona
        {
            Name = "strict_100pct_compliant",
            Title = "100% Deterministic Compliant Runner",
            Description = "Executes every planned session cleanly with zero misses to audit pure Coach periodization.",
            PlannedSessionExecutionProb = 1.0,
            Z2OverpaceProb = 0.0,
            TimeCrunchOverrideProb = 0.0,
            FatigueRestOverrideProb = 0.0,
            SpontaneousWatchSwapProb = 0.0,
            ComplaintNoteOnStrainProb = 0.0,
            IllnessEpisodeProbPerWeek = 0.0
        };
        var strategy = new RollingAutopilotStrategy(new SimulationStubLlmClient());

        // SimulationStubLlmClient prescribes static Long Runs and never inserts a week-4 deload -> Scorecard must expose this!
        var sixWeekResult = await ClosedLoopCoachSimulator.RunPersonaAsync(
            data.Profile, "berni", data.Activities, data.WellnessRecords, data.RunReviews,
            strictCompliant, baseline, "stub", strategy,
            new ClosedLoopSimulationOptions { StartDate = startDate, HorizonDays = 42, Seed = 42 });

        Assert.That(sixWeekResult.Scorecard.ConsecutiveBuildWeeksPeak, Is.GreaterThanOrEqualTo(4));
        var q4 = sixWeekResult.Scorecard.Dimensions.Single(d => d.Code == "COACH-Q4");
        Assert.That(q4.Status, Is.EqualTo("warn"));
        Assert.That(sixWeekResult.Scorecard.ActionableCoachImprovements.Any(i => i.Contains("Deload", StringComparison.OrdinalIgnoreCase)), Is.True);
    }

    [Test]
    public void CliSimulateLoopRunsCorePersonasAndWritesCleanComparisonArtifacts()
    {
        var tempOut = Path.Combine(Path.GetTempPath(), $"laufen-simloop-{Guid.NewGuid():N}");
        try
        {
            using var stdout = new StringWriter();
            using var stderr = new StringWriter();

            var exitCode = LaufenCliRunner.Run(
                [
                    "simulate-loop",
                    "--athlete", "berni",
                    "--persona", "core",
                    "--days", "14",
                    "--seed", "42",
                    "--provider", "stub",
                    "--output-dir", tempOut,
                    "--json"
                ],
                stdout,
                stderr,
                AppContext.BaseDirectory);

            Assert.That(exitCode, Is.EqualTo(0), stderr.ToString());
            using var doc = JsonDocument.Parse(stdout.ToString());
            Assert.That(doc.RootElement.GetProperty("runs").GetArrayLength(), Is.EqualTo(2));

            var compMdPath = Path.Combine(tempOut, "comparison_report.md");
            Assert.That(File.Exists(compMdPath), Is.True);
            var md = File.ReadAllText(compMdPath);
            Assert.That(md, Does.Contain("Side-by-Side Persona Outcomes"));
            Assert.That(md, Does.Not.Contain("/home/"));
        }
        finally
        {
            if (Directory.Exists(tempOut))
            {
                Directory.Delete(tempOut, recursive: true);
            }
        }
    }
}
