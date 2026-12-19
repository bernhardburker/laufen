using System.Net;
using System.Text;
using Laufen.Domain;
using Laufen.Infrastructure;
using NUnit.Framework;

namespace Laufen.Tests;

public class AutopilotCoachTests
{
    private static WorkspaceLayout ResolveRepositoryLayout() =>
        TestWorkspaceHelper.GetFixtureLayout();

    private const string ValidBerniReentryPlanJson = """
        {
          "trigger": "morning_sync",
          "reference_date": "2026-11-25",
          "horizon_days": 14,
          "health_state": "ReEntry",
          "operations": [
            { "date": "2026-11-25", "operation": "delete", "event_id": 160591207, "reason": "Defer threshold until 2 clean post-break base runs" },
            {
              "date": "2026-11-25",
              "operation": "upsert",
              "workout": {
                "title": "Re-Entry Aerobic Base 45m",
                "session_type": "easy_run",
                "coaching_notes": "Keep effort strictly in Zone 2 HR and take walking breaks on hills.",
                "steps": [
                  { "kind": "warmup", "duration_seconds": 600, "target": { "modality": "hr_zone", "hr_zone_start": 1 } },
                  { "kind": "steady", "duration_seconds": 1800, "target": { "modality": "hr_zone", "hr_zone_start": 2 } },
                  { "kind": "cooldown", "duration_seconds": 300, "target": { "modality": "hr_zone", "hr_zone_start": 1 } }
                ]
              }
            },
            {
              "date": "2026-11-28",
              "operation": "upsert",
              "workout": {
                "title": "Aerobic Long Run 60m",
                "session_type": "long_run",
                "steps": [
                  { "kind": "warmup", "duration_seconds": 600, "target": { "modality": "hr_zone", "hr_zone_start": 1 } },
                  { "kind": "steady", "duration_seconds": 2700, "target": { "modality": "hr_zone", "hr_zone_start": 2 } },
                  { "kind": "cooldown", "duration_seconds": 300, "target": { "modality": "hr_zone", "hr_zone_start": 1 } }
                ]
              }
            },
            {
              "date": "2026-12-01",
              "operation": "upsert",
              "workout": {
                "title": "Controlled Threshold 4x5m Z4",
                "session_type": "threshold_intervals",
                "steps": [
                  { "kind": "warmup", "duration_seconds": 600, "target": { "modality": "hr_zone", "hr_zone_start": 1, "hr_zone_end": 2 } },
                  {
                    "kind": "repeat",
                    "reps": 4,
                    "work": { "duration_seconds": 300, "target": { "modality": "hr_zone", "hr_zone_start": 4 } },
                    "recovery": { "duration_seconds": 120, "target": { "modality": "hr_zone", "hr_zone_start": 1 } }
                  },
                  { "kind": "cooldown", "duration_seconds": 600, "target": { "modality": "hr_zone", "hr_zone_start": 1 } }
                ]
              }
            }
          ],
          "rationale": {
            "observations": ["10d break ended Nov 22 with 1 clean 43m Z2 comeback run", "Wellness is 3d stale"],
            "tradeoff_weighed": "Re-entry durability before resuming Z4 threshold",
            "progression_intent": "Complete 2nd Z2 session today, 60m Long Run Sat, resume 4x5m Z4 Dec 1",
            "rejected_alternative": "Threshold today rejected by re-entry ramp-up requirement"
          },
          "updated_compass": {
            "updated_at": "2026-11-25",
            "current_block_focus": "Post-break aerobic consolidation -> threshold reintroduction",
            "base_milestone": "Progress long run to 60m Z2",
            "quality_milestone": "Reintroduce 4x5m Z4 after 2 clean base runs",
            "observed_athlete_patterns": ["Back pause ended Nov 22 with clean 100% Z1/Z2 comeback"],
            "last_decision_summary": "Replaced split A/B with 45m Z2 today and scheduled threshold Dec 1",
            "health_state": "ReEntry",
            "auto_event_ids": [160591207, 160252764]
          }
        }
        """;

    private const string PrematureThresholdJson = """
        {
          "trigger": "morning_sync",
          "reference_date": "2026-11-25",
          "horizon_days": 14,
          "health_state": "ReEntry",
          "operations": [
            { "date": "2026-11-25", "operation": "delete", "event_id": 160252764 },
            {
              "date": "2026-11-25",
              "operation": "upsert",
              "workout": {
                "title": "Premature Threshold 4x5m Z4",
                "session_type": "threshold_intervals",
                "steps": [
                  { "kind": "warmup", "duration_seconds": 600, "target": { "modality": "hr_zone", "hr_zone_start": 1, "hr_zone_end": 2 } },
                  {
                    "kind": "repeat",
                    "reps": 4,
                    "work": { "duration_seconds": 300, "target": { "modality": "hr_zone", "hr_zone_start": 4 } },
                    "recovery": { "duration_seconds": 120, "target": { "modality": "hr_zone", "hr_zone_start": 1 } }
                  },
                  { "kind": "cooldown", "duration_seconds": 600, "target": { "modality": "hr_zone", "hr_zone_start": 1 } }
                ]
              }
            }
          ],
          "rationale": {
            "observations": ["TSB +4.9"],
            "tradeoff_weighed": "Fresh TSB vs recent break",
            "progression_intent": "Immediate threshold",
            "rejected_alternative": "Easy run"
          },
          "updated_compass": {
            "updated_at": "2026-11-25",
            "current_block_focus": "Threshold",
            "base_milestone": "60m",
            "quality_milestone": "4x5m",
            "observed_athlete_patterns": [],
            "last_decision_summary": "Threshold today",
            "health_state": "ReEntry",
            "auto_event_ids": [160591207, 160252764]
          }
        }
        """;

    private static CoachIntelligenceDossier BuildRealBerniDossier(BlockCompassSnapshot? currentCompass = null)
    {
        var layout = ResolveRepositoryLayout();
        var registry = AthleteDataRepository.LoadRegistry(layout);
        var berni = AthleteDataRepository.LoadAthleteData(layout, registry, "berni");
        var refDate = new DateOnly(2026, 11, 25);

        return CoachIntelligenceDossierBuilder.Build(
            berni.Profile,
            berni.Activities,
            berni.WellnessRecords,
            berni.RunReviews,
            berni.CalendarEvents,
            refDate,
            refDate,
            autoEventIds: new HashSet<long> { 160591207, 160252764 },
            currentCompass: currentCompass);
    }

    [Test]
    public async Task RollingAutopilotStrategyPlansValid14DayReentryScheduleOnRealBerniData()
    {
        var dossier = BuildRealBerniDossier();
        var stub = new StubLlmClient([ValidBerniReentryPlanJson]);
        var strategy = new RollingAutopilotStrategy(stub);

        var outcome = await strategy.PlanAsync(new CoachPlanningContext
        {
            Dossier = dossier,
            Trigger = "morning_sync",
            TimestampUtc = new DateTimeOffset(2026, 11, 25, 6, 0, 0, TimeSpan.Zero)
        });

        Assert.That(outcome.Success, Is.True, outcome.FailureReason);
        Assert.That(outcome.Attempts, Has.Count.EqualTo(1));
        Assert.That(outcome.ReconciledSchedule, Is.Not.Null);
        Assert.That(outcome.ReconciledSchedule!.WatchCommitWindow, Has.Count.EqualTo(3));
        Assert.That(outcome.TraceEntry.Success, Is.True);
        Assert.That(outcome.TraceEntry.UpsertCount, Is.EqualTo(3));

        var systemPrompt = stub.RecordedRequests[0].SystemPrompt;
        Assert.That(systemPrompt, Does.Contain("PreferredRunDays"));
        Assert.That(systemPrompt, Does.Contain("QualityPaceTargetsMinPerKm"));
        Assert.That(systemPrompt, Does.Contain("injury/illness clues"));

        var userPrompt = stub.RecordedRequests[0].UserPrompt;
        Assert.That(userPrompt, Does.Contain("160591207"));
        Assert.That(userPrompt, Does.Contain("143,152,160,169,192"));
        Assert.That(userPrompt, Does.Contain("Wellness data is stale"));
        Assert.That(userPrompt, Does.Contain("QualityPaceTargetsMinPerKm"));
        Assert.That(userPrompt, Does.Contain("intervals_1k"));
        Assert.That(userPrompt, Does.Contain("tempo_run"));
        Assert.That(userPrompt, Does.Contain("PreferredRunDays"));
        Assert.That(userPrompt, Does.Not.Contain("06:30 - 07:00"));
        Assert.That(userPrompt, Does.Not.Contain("06:40 - 07:15"));
    }

    private static BlockCompassSnapshot SickHoldCompass() => new()
    {
        UpdatedAt = new DateOnly(2026, 11, 24),
        CurrentBlockFocus = "Recovery from illness",
        BaseMilestone = "2 clean Z2 runs",
        QualityMilestone = "Paused during SickHold",
        ObservedAthletePatterns = [],
        LastDecisionSummary = "Hold all runs",
        HealthState = "SickHold",
        AutoEventIds = [160591207, 160252764]
    };

    [Test]
    public async Task RollingAutopilotStrategySelfCorrectsAfterGatekeeperRejection()
    {
        var dossier = BuildRealBerniDossier(SickHoldCompass());
        var stub = new StubLlmClient([PrematureThresholdJson, ValidBerniReentryPlanJson]);
        var strategy = new RollingAutopilotStrategy(stub);

        var outcome = await strategy.PlanAsync(new CoachPlanningContext
        {
            Dossier = dossier,
            Trigger = "morning_sync",
            MaxValidationRetries = 1
        });

        Assert.That(outcome.Success, Is.True, outcome.FailureReason);
        Assert.That(outcome.Attempts, Has.Count.EqualTo(2));
        Assert.That(outcome.Attempts[0].ValidationErrors.Select(e => e.Code), Does.Contain("reentry_requires_base_before_quality"));
        Assert.That(outcome.Attempts[1].ValidationErrors, Is.Empty);
        Assert.That(stub.RecordedRequests, Has.Count.EqualTo(2));
        Assert.That(stub.RecordedRequests[1].UserPrompt, Does.Contain("reentry_requires_base_before_quality"));
    }

    [Test]
    public async Task RollingAutopilotStrategyFailsSafelyWhenRetriesExhaustedOrLlmErrors()
    {
        var dossier = BuildRealBerniDossier(SickHoldCompass());

        var failingValidationStub = new StubLlmClient([PrematureThresholdJson, PrematureThresholdJson]);
        var failedOutcome = await new RollingAutopilotStrategy(failingValidationStub).PlanAsync(new CoachPlanningContext
        {
            Dossier = dossier,
            Trigger = "morning_sync",
            MaxValidationRetries = 1
        });

        Assert.That(failedOutcome.Success, Is.False);
        Assert.That(failedOutcome.ReconciledSchedule, Is.Null);
        Assert.That(failedOutcome.Attempts, Has.Count.EqualTo(2));
        Assert.That(failedOutcome.TraceEntry.Success, Is.False);
        Assert.That(failedOutcome.FailureReason, Does.Contain("reentry_requires_base_before_quality"));

        var errorStub = new StubLlmClient([new LlmResponse(false, string.Empty, "Simulated timeout", "stub", 1.2)]);
        var errorOutcome = await new RollingAutopilotStrategy(errorStub).PlanAsync(new CoachPlanningContext
        {
            Dossier = dossier,
            Trigger = "morning_sync",
            MaxValidationRetries = 0
        });

        Assert.That(errorOutcome.Success, Is.False);
        Assert.That(errorOutcome.FailureReason, Does.Contain("Simulated timeout"));
        Assert.That(errorOutcome.TraceEntry.Success, Is.False);
    }

    [Test]
    public void PromptBuilderExtractsJsonFromMarkdownCodeFencesAndProse()
    {
        const string fenced = """
            Here is your updated 14-day schedule:
            ```json
            {
              "note": "Brace } inside string should not break extraction",
              "horizon_days": 14
            }
            ```
            Hope this helps!
            """;

        var extracted = AutopilotPromptBuilder.ExtractJsonPayload(fenced);
        Assert.That(extracted, Does.StartWith("{"));
        Assert.That(extracted, Does.EndWith("}"));
        Assert.That(extracted, Does.Contain("\"horizon_days\": 14"));
    }

    [Test]
    public void AutopilotStateStorePersistsCompassAndTraceInIsolatedTempDirectory()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"laufen-state-test-{Guid.NewGuid():N}");
        var athletesDir = Path.Combine(tempRoot, "athletes");
        Directory.CreateDirectory(Path.Combine(athletesDir, "berni"));
        var layout = new WorkspaceLayout(tempRoot, athletesDir);

        try
        {
            Assert.That(AutopilotStateStore.LoadBlockCompass(layout, "berni"), Is.Null);

            var compass = new BlockCompassSnapshot
            {
                UpdatedAt = new DateOnly(2026, 11, 25),
                CurrentBlockFocus = "Aerobic consolidation",
                BaseMilestone = "60m Z2",
                QualityMilestone = "4x5m Z4",
                ObservedAthletePatterns = ["Clean comeback"],
                LastDecisionSummary = "Easy 45m Z2 today",
                HealthState = "ReEntry",
                AutoEventIds = [160591207]
            };

            AutopilotStateStore.SaveBlockCompass(layout, "berni", compass);
            var loaded = AutopilotStateStore.LoadBlockCompass(layout, "berni");
            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded!.HealthState, Is.EqualTo("ReEntry"));

            var trace = new AutopilotDecisionTraceEntry
            {
                Timestamp = new DateTimeOffset(2026, 11, 25, 6, 0, 0, TimeSpan.Zero),
                AthleteId = "i697752",
                ReferenceDate = new DateOnly(2026, 11, 25),
                Trigger = "morning_sync",
                Success = true,
                Model = "stub-model",
                AttemptCount = 1,
                HealthState = "ReEntry",
                UpsertCount = 3,
                DeleteCount = 1,
                WatchWindowDates = [new DateOnly(2026, 11, 25)],
                PreviewWindowDates = [],
                ProjectedEndingCtl = 13.5,
                ProjectedEndingAtl = 14.0,
                ProjectedMinTsb = -4.2,
                ValidationErrors = [],
                Rationale = null,
                FailureReason = null
            };

            AutopilotStateStore.AppendDecisionTrace(layout, "berni", trace);
            var tracePath = Path.Combine(athletesDir, "berni", "decision_trace_dotnet.jsonl");
            Assert.That(File.Exists(tracePath), Is.True);
            var lines = File.ReadAllLines(tracePath);
            Assert.That(lines, Has.Length.EqualTo(1));
            Assert.That(lines[0], Does.Contain("\"athlete_id\":\"i697752\""));
        }
        finally
        {
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, recursive: true);
            }
        }
    }

    [Test]
    public async Task GeminiApiClientParsesMockedHttpResponseCleanly()
    {
        string? capturedBody = null;
        string? capturedUrl = null;
        using var handler = new StubHttpMessageHandler(req =>
        {
            capturedUrl = req.RequestUri?.ToString();
            capturedBody = req.Content?.ReadAsStringAsync().GetAwaiter().GetResult();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"candidates":[{"content":{"parts":[{"text":"{\"ok\":true}"}]}}]}""",
                    Encoding.UTF8,
                    "application/json")
            };
        });
        using var httpClient = new HttpClient(handler);
        var client = new GeminiApiLlmClient("fake-key", "gemini-4-hydrogen", httpClient, fallbackToAgy: false);

        var resp = await client.GenerateAsync(new LlmRequest("sys-guardrail", "user-prompt"));
        Assert.That(resp.Success, Is.True);
        Assert.That(resp.Text, Is.EqualTo("{\"ok\":true}"));
        Assert.That(resp.Model, Is.EqualTo("gemini-4-hydrogen"));
        Assert.That(capturedUrl, Does.Contain("gemini-4-hydrogen:generateContent"));
        Assert.That(capturedBody, Does.Contain("\"systemInstruction\""));
        Assert.That(capturedBody, Does.Contain("sys-guardrail"));
    }

    [Test]
    public async Task GeminiApiClientFallsBackFromHydrogenToSecondaryModelAndThenToAgy()
    {
        var requestedUrls = new List<string>();
        using var secondaryOkHandler = new StubHttpMessageHandler(req =>
        {
            var uri = req.RequestUri?.ToString() ?? string.Empty;
            requestedUrls.Add(uri);
            if (uri.Contains("gemini-4-hydrogen", StringComparison.Ordinal))
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = new StringContent("{\"error\":\"overloaded\"}", Encoding.UTF8, "application/json")
                };
            }

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"candidates":[{"content":{"parts":[{"text":"{\"fallback\":\"flash\"}"}]}}]}""",
                    Encoding.UTF8,
                    "application/json")
            };
        });

        using var httpClient1 = new HttpClient(secondaryOkHandler);
        var client1 = new GeminiApiLlmClient(
            apiKey: "fake-key",
            model: "gemini-4-hydrogen",
            httpClient: httpClient1,
            fallbackModels: ["gemini-3.8-flash"],
            fallbackToAgy: false);

        var resp1 = await client1.GenerateAsync(new LlmRequest("sys", "user"));
        Assert.That(resp1.Success, Is.True);
        Assert.That(resp1.Model, Is.EqualTo("gemini-3.8-flash"));
        Assert.That(requestedUrls, Has.Count.EqualTo(2));

        using var allApiFailHandler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Content = new StringContent("{\"error\":\"RESOURCE_EXHAUSTED\"}", Encoding.UTF8, "application/json")
            });
        using var httpClient2 = new HttpClient(allApiFailHandler);
        var stubAgy = new StubLlmClient(["{\"fallback\":\"agy-cli\"}"], model: "Gemini 4 Hydrogen (Medium)");
        var client2 = new GeminiApiLlmClient(
            apiKey: "fake-key",
            model: "gemini-4-hydrogen",
            httpClient: httpClient2,
            fallbackModels: ["gemini-3.8-flash"],
            fallbackToAgy: true,
            agyFallbackClient: stubAgy);

        var resp2 = await client2.GenerateAsync(new LlmRequest("sys", "user"));
        Assert.That(resp2.Success, Is.True);
        Assert.That(resp2.Text, Is.EqualTo("{\"fallback\":\"agy-cli\"}"));
        Assert.That(resp2.Model, Is.EqualTo("Gemini 4 Hydrogen (Medium)"));
        Assert.That(stubAgy.RecordedRequests, Has.Count.EqualTo(1));
    }

    [Test]
    public void AgyLlmClientBuildsNonInteractiveArgumentsWithoutBarePrintFlag()
    {
        var client = new AgyLlmClient(model: "test-model", useSandbox: true);
        var args = client.BuildArguments(120);

        Assert.That(args, Does.Not.Contain("--print"));
        Assert.That(args, Does.Contain("--input-format"));
        Assert.That(args, Does.Contain("--output-format"));
        Assert.That(args, Does.Contain("--print-timeout"));
        Assert.That(args, Does.Contain("--model"));
        Assert.That(args, Does.Contain("test-model"));
        Assert.That(args, Does.Contain("--project"));
        Assert.That(args, Does.Contain(AgyLlmClient.DefaultProject));
    }

    [Test]
    public void AgyLlmClientSupportsCustomAndDisabledProjectArgument()
    {
        var custom = new AgyLlmClient(project: "custom-project-id").BuildArguments(60);
        Assert.That(custom, Does.Contain("--project"));
        Assert.That(custom, Does.Contain("custom-project-id"));

        var disabled = new AgyLlmClient(project: "none").BuildArguments(60);
        Assert.That(disabled, Does.Not.Contain("--project"));
    }

    [Test]
    public async Task GeminiApiClientFallsBackWhenCandidateHasNoContent()
    {
        var requestedUrls = new List<string>();
        using var handler = new StubHttpMessageHandler(req =>
        {
            var uri = req.RequestUri?.ToString() ?? string.Empty;
            requestedUrls.Add(uri);
            if (uri.Contains("gemini-4-hydrogen", StringComparison.Ordinal))
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        """{"candidates":[{"finishReason":"SAFETY"}]}""",
                        Encoding.UTF8,
                        "application/json")
                };
            }

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"candidates":[{"content":{"parts":[{"text":"{\"fallback\":\"flash\"}"}]}}]}""",
                    Encoding.UTF8,
                    "application/json")
            };
        });

        using var httpClient = new HttpClient(handler);
        var client = new GeminiApiLlmClient(
            apiKey: "fake-key",
            model: "gemini-4-hydrogen",
            httpClient: httpClient,
            fallbackModels: ["gemini-3.8-flash"],
            fallbackToAgy: false);

        var resp = await client.GenerateAsync(new LlmRequest("sys", "user"));
        Assert.That(resp.Success, Is.True);
        Assert.That(resp.Model, Is.EqualTo("gemini-3.8-flash"));
        Assert.That(requestedUrls, Has.Count.EqualTo(2));
    }

    [Test]
    public void GeminiApiClientPropagatesCallerCancellationWithoutFallback()
    {
        using var cts = new CancellationTokenSource();
        var requestCount = 0;
        using var handler = new StubHttpMessageHandler(_ =>
        {
            requestCount++;
            cts.Cancel();
            throw new TaskCanceledException("Cancelled by caller", null, cts.Token);
        });

        using var httpClient = new HttpClient(handler);
        var stubAgy = new StubLlmClient(["{\"fallback\":\"agy\"}"], model: "agy-model");
        var client = new GeminiApiLlmClient(
            apiKey: "fake-key",
            model: "gemini-4-hydrogen",
            httpClient: httpClient,
            fallbackModels: ["gemini-3.8-flash"],
            fallbackToAgy: true,
            agyFallbackClient: stubAgy);

        Assert.ThrowsAsync<TaskCanceledException>(async () =>
            await client.GenerateAsync(new LlmRequest("sys", "user"), cts.Token));
        Assert.That(requestCount, Is.EqualTo(1));
        Assert.That(stubAgy.RecordedRequests, Is.Empty);
    }

    [Test]
    public void GeminiApiClientNormalizesPlaceholderKeysToNull()
    {
        Assert.That(GeminiApiLlmClient.NormalizeApiKey("YOUR_GEMINI_API_KEY_HERE"), Is.Null);
        Assert.That(GeminiApiLlmClient.NormalizeApiKey("  YOUR_GEMINI_API_KEY_HERE  "), Is.Null);
        Assert.That(GeminiApiLlmClient.NormalizeApiKey("   "), Is.Null);
        Assert.That(GeminiApiLlmClient.NormalizeApiKey(" real-key "), Is.EqualTo("real-key"));
    }

    [Test]
    [NonParallelizable]
    public void LlmClientFactoryResolveEffectiveProviderDefaultsToGeminiAndRespectsPrecedence()
    {
        var previousProvider = Environment.GetEnvironmentVariable("LLM_PROVIDER");
        var tempRoot = Path.Combine(Path.GetTempPath(), $"laufen-provider-test-{Guid.NewGuid():N}");
        var athletesDir = Path.Combine(tempRoot, "athletes");
        Directory.CreateDirectory(athletesDir);
        var layout = new WorkspaceLayout(tempRoot, athletesDir);

        try
        {
            Environment.SetEnvironmentVariable("LLM_PROVIDER", null);

            Assert.That(LlmClientFactory.DefaultProvider, Is.EqualTo("gemini"));
            Assert.That(LlmClientFactory.ResolveEffectiveProvider(null), Is.EqualTo("gemini"));
            Assert.That(LlmClientFactory.ResolveEffectiveProvider(null, layout), Is.EqualTo("gemini"));

            File.WriteAllText(Path.Combine(tempRoot, ".env"), "LLM_PROVIDER=agy\n", Encoding.UTF8);
            Assert.That(LlmClientFactory.ResolveEffectiveProvider(null, layout), Is.EqualTo("agy"));
            Assert.That(LlmClientFactory.ResolveEffectiveProvider("stub", layout), Is.EqualTo("stub"));

            Environment.SetEnvironmentVariable("LLM_PROVIDER", "agy");
            Assert.That(LlmClientFactory.ResolveEffectiveProvider(null), Is.EqualTo("agy"));
            Assert.That(LlmClientFactory.ResolveEffectiveProvider("gemini", layout), Is.EqualTo("gemini"));
        }
        finally
        {
            Environment.SetEnvironmentVariable("LLM_PROVIDER", previousProvider);
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, recursive: true);
            }
        }
    }

    [Test]
    [NonParallelizable]
    public async Task GeminiApiClientWithoutApiKeyFallsBackToAgyOrReturnsError()
    {
        var previousGeminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        var previousAssistantKey = Environment.GetEnvironmentVariable("ASSISTANT_API_KEY");

        try
        {
            Environment.SetEnvironmentVariable("GEMINI_API_KEY", null);
            Environment.SetEnvironmentVariable("ASSISTANT_API_KEY", null);

            using var unusedHandler = new StubHttpMessageHandler(_ =>
                throw new InvalidOperationException("HTTP endpoint must not be called when API key is missing."));
            using var httpClient = new HttpClient(unusedHandler);
            var stubAgy = new StubLlmClient(["{\"fallback\":\"agy-no-key\"}"], model: "agy-default");

            var clientWithFallback = new GeminiApiLlmClient(
                apiKey: null,
                httpClient: httpClient,
                fallbackToAgy: true,
                agyFallbackClient: stubAgy);

            var respFallback = await clientWithFallback.GenerateAsync(new LlmRequest("sys", "user"));
            Assert.That(respFallback.Success, Is.True);
            Assert.That(respFallback.Text, Is.EqualTo("{\"fallback\":\"agy-no-key\"}"));
            Assert.That(respFallback.Model, Is.EqualTo("agy-default"));
            Assert.That(stubAgy.RecordedRequests, Has.Count.EqualTo(1));

            var clientNoFallback = new GeminiApiLlmClient(
                apiKey: "YOUR_GEMINI_API_KEY_HERE",
                httpClient: httpClient,
                fallbackToAgy: false);

            var respError = await clientNoFallback.GenerateAsync(new LlmRequest("sys", "user"));
            Assert.That(respError.Success, Is.False);
            Assert.That(respError.Error, Does.Contain("GEMINI_API_KEY is not set."));
        }
        finally
        {
            Environment.SetEnvironmentVariable("GEMINI_API_KEY", previousGeminiKey);
            Environment.SetEnvironmentVariable("ASSISTANT_API_KEY", previousAssistantKey);
        }
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(handler(request));
        }
    }
}
