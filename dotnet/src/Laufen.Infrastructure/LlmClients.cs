using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Laufen.Domain;

namespace Laufen.Infrastructure;

/// <summary>
/// Deterministic stub LLM client for offline tests, self-correction verification, and dry-run previews.
/// </summary>
public sealed class StubLlmClient : ILlmClient
{
    private readonly Queue<LlmResponse> _queuedResponses;
    private readonly Func<LlmRequest, LlmResponse>? _responseFactory;
    private readonly List<LlmRequest> _recordedRequests = [];
    private readonly string _model;

    public StubLlmClient(IEnumerable<string> rawJsonResponses, string model = "stub-model")
    {
        ArgumentNullException.ThrowIfNull(rawJsonResponses);
        _model = model;
        _queuedResponses = new Queue<LlmResponse>(
            rawJsonResponses.Select(text => new LlmResponse(true, text, null, model, 0.01)));
    }

    public StubLlmClient(IEnumerable<LlmResponse> responses, string model = "stub-model")
    {
        ArgumentNullException.ThrowIfNull(responses);
        _model = model;
        _queuedResponses = new Queue<LlmResponse>(responses);
    }

    public StubLlmClient(Func<LlmRequest, LlmResponse> responseFactory, string model = "stub-model")
    {
        ArgumentNullException.ThrowIfNull(responseFactory);
        _model = model;
        _queuedResponses = new Queue<LlmResponse>();
        _responseFactory = responseFactory;
    }

    public IReadOnlyList<LlmRequest> RecordedRequests => _recordedRequests;

    public Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        _recordedRequests.Add(request);

        if (_responseFactory is not null)
        {
            return Task.FromResult(_responseFactory(request));
        }

        if (_queuedResponses.Count == 0)
        {
            return Task.FromResult(new LlmResponse(
                false,
                string.Empty,
                "StubLlmClient queue exhausted.",
                _model,
                0.0));
        }

        var next = _queuedResponses.Count == 1
            ? _queuedResponses.Peek()
            : _queuedResponses.Dequeue();
        return Task.FromResult(next);
    }
}

/// <summary>
/// Executes the local Antigravity CLI (<c>agy</c>) in non-interactive print mode.
/// </summary>
public sealed partial class AgyLlmClient : ILlmClient
{
    public const string DefaultProject = "laufen-coach";

    private readonly string? _explicitBinaryPath;
    private readonly string? _model;
    private readonly string? _project;
    private readonly TimeSpan _timeout;
    private readonly bool _useSandbox;

    [GeneratedRegex(@"file://(?<path>[^\s)\]]+\.(?:md|json|txt))", RegexOptions.CultureInvariant)]
    private static partial Regex ArtifactFileUriPattern();

    public AgyLlmClient(
        string? explicitBinaryPath = null,
        string? model = null,
        TimeSpan? timeout = null,
        bool useSandbox = true,
        string? project = null)
    {
        _explicitBinaryPath = string.IsNullOrWhiteSpace(explicitBinaryPath) ? null : explicitBinaryPath.Trim();
        var envModel = Environment.GetEnvironmentVariable("AGY_MODEL");
        _model = !string.IsNullOrWhiteSpace(model)
            ? model.Trim()
            : (string.IsNullOrWhiteSpace(envModel) ? null : envModel.Trim());
        var resolvedProject = !string.IsNullOrWhiteSpace(project)
            ? project.Trim()
            : Environment.GetEnvironmentVariable("AGY_PROJECT")?.Trim();
        _project = string.IsNullOrWhiteSpace(resolvedProject)
            ? DefaultProject
            : (string.Equals(resolvedProject, "none", StringComparison.OrdinalIgnoreCase)
                || string.Equals(resolvedProject, "default", StringComparison.OrdinalIgnoreCase)
                ? null
                : resolvedProject);
        _timeout = timeout ?? TimeSpan.FromSeconds(180);
        _useSandbox = useSandbox;
    }

    public string? ResolveBinaryPath()
    {
        if (!string.IsNullOrWhiteSpace(_explicitBinaryPath))
        {
            return File.Exists(_explicitBinaryPath) ? _explicitBinaryPath : null;
        }

        var envBin = Environment.GetEnvironmentVariable("AGY_BIN");
        if (!string.IsNullOrWhiteSpace(envBin) && File.Exists(envBin))
        {
            return envBin;
        }

        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        foreach (var dir in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var candidate = Path.Combine(dir, "agy");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        var homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (!string.IsNullOrWhiteSpace(homeDir))
        {
            var localBin = Path.Combine(homeDir, ".local", "bin", "agy");
            if (File.Exists(localBin))
            {
                return localBin;
            }
        }

        return null;
    }

    public async Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var binary = ResolveBinaryPath();
        if (binary is null)
        {
            return new LlmResponse(
                false,
                string.Empty,
                "agy CLI binary not found. Ensure 'agy' is installed or set AGY_BIN.",
                _model);
        }

        var timeoutSeconds = Math.Max(1, (int)Math.Ceiling(_timeout.TotalSeconds));
        var startInfo = new ProcessStartInfo
        {
            FileName = binary,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        foreach (var arg in BuildArguments(timeoutSeconds))
        {
            startInfo.ArgumentList.Add(arg);
        }

        var fullPrompt = string.IsNullOrWhiteSpace(request.SystemPrompt)
            ? request.UserPrompt
            : $"System Instruction:\n{request.SystemPrompt}\n\nUser Request:\n{request.UserPrompt}";

        var sw = Stopwatch.StartNew();
        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
            {
                return new LlmResponse(false, string.Empty, "Failed to start agy process.", _model, sw.Elapsed.TotalSeconds);
            }

            await using (var stdin = new StreamWriter(process.StandardInput.BaseStream, new UTF8Encoding(false)))
            {
                await stdin.WriteAsync(fullPrompt.AsMemory(), cancellationToken).ConfigureAwait(false);
                await stdin.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(_timeout);

            var stdoutTask = process.StandardOutput.ReadToEndAsync(timeoutCts.Token);
            var stderrTask = process.StandardError.ReadToEndAsync(timeoutCts.Token);
            await process.WaitForExitAsync(timeoutCts.Token).ConfigureAwait(false);

            var rawStdout = await stdoutTask.ConfigureAwait(false);
            var rawStderr = await stderrTask.ConfigureAwait(false);
            sw.Stop();

            if (process.ExitCode != 0)
            {
                var errMsg = string.IsNullOrWhiteSpace(rawStderr)
                    ? $"agy exited with code {process.ExitCode}."
                    : rawStderr.Trim();
                return new LlmResponse(false, rawStdout, errMsg, _model ?? "agy-default", sw.Elapsed.TotalSeconds);
            }

            var resolved = InlineArtifactIfPresent(rawStdout);
            return new LlmResponse(true, resolved, null, _model ?? "agy-default", sw.Elapsed.TotalSeconds);
        }
        catch (OperationCanceledException)
        {
            sw.Stop();
            return new LlmResponse(false, string.Empty, $"agy execution timed out or cancelled after {sw.Elapsed.TotalSeconds:F1}s.", _model, sw.Elapsed.TotalSeconds);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            sw.Stop();
            return new LlmResponse(false, string.Empty, $"Failed to invoke agy: {ex.Message}", _model, sw.Elapsed.TotalSeconds);
        }
    }

    public IReadOnlyList<string> BuildArguments(int timeoutSeconds)
    {
        var args = new List<string>
        {
            "--print-timeout",
            string.Create(CultureInfo.InvariantCulture, $"{timeoutSeconds}s"),
            "--input-format",
            "text",
            "--output-format",
            "text",
            "--disable-slash-commands",
            "--dangerously-skip-permissions"
        };

        if (_useSandbox)
        {
            args.Add("--sandbox");
        }

        if (!string.IsNullOrWhiteSpace(_model))
        {
            args.Add("--model");
            args.Add(_model);
        }

        if (!string.IsNullOrWhiteSpace(_project))
        {
            args.Add("--project");
            args.Add(_project);
        }

        return args;
    }

    private static string InlineArtifactIfPresent(string rawStdout)
    {
        var match = ArtifactFileUriPattern().Match(rawStdout);
        if (match.Success)
        {
            var path = match.Groups["path"].Value;
            if (File.Exists(path))
            {
                return File.ReadAllText(path, Encoding.UTF8);
            }
        }

        return rawStdout;
    }
}

/// <summary>
/// Direct Google Gemini REST API client using <see cref="HttpClient"/> with 1-step API fallback and <c>agy</c> CLI fallback.
/// </summary>
public sealed class GeminiApiLlmClient : ILlmClient
{
    public const string DefaultPrimaryModel = "gemini-4-hydrogen";
    public const string DefaultFallbackModel = "gemini-3.8-flash";

    private static readonly HttpClient SharedHttpClient = new() { Timeout = TimeSpan.FromSeconds(90) };

    private readonly string _apiKey;
    private readonly string _model;
    private readonly IReadOnlyList<string> _fallbackModels;
    private readonly bool _fallbackToAgy;
    private readonly ILlmClient? _agyFallbackClient;
    private readonly HttpClient _httpClient;

    public GeminiApiLlmClient(
        string? apiKey = null,
        string? model = null,
        HttpClient? httpClient = null,
        IReadOnlyList<string>? fallbackModels = null,
        bool? fallbackToAgy = null,
        ILlmClient? agyFallbackClient = null)
    {
        _apiKey = NormalizeApiKey(apiKey)
            ?? NormalizeApiKey(Environment.GetEnvironmentVariable("GEMINI_API_KEY"))
            ?? NormalizeApiKey(Environment.GetEnvironmentVariable("ASSISTANT_API_KEY"))
            ?? string.Empty;

        var envModel = Environment.GetEnvironmentVariable("GEMINI_MODEL");
        _model = !string.IsNullOrWhiteSpace(model)
            ? model.Trim()
            : (!string.IsNullOrWhiteSpace(envModel) ? envModel.Trim() : DefaultPrimaryModel);

        if (fallbackModels is not null)
        {
            _fallbackModels = fallbackModels
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim())
                .ToList();
        }
        else
        {
            var envFallbacks = Environment.GetEnvironmentVariable("GEMINI_FALLBACK_MODELS");
            _fallbackModels = envFallbacks is not null
                ? envFallbacks.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
                : [DefaultFallbackModel];
        }

        if (fallbackToAgy.HasValue)
        {
            _fallbackToAgy = fallbackToAgy.Value;
        }
        else
        {
            var envAgyFb = Environment.GetEnvironmentVariable("GEMINI_FALLBACK_TO_AGY");
            _fallbackToAgy = string.IsNullOrWhiteSpace(envAgyFb)
                || envAgyFb.Trim().ToLowerInvariant() is "1" or "true" or "yes" or "on";
        }

        _agyFallbackClient = agyFallbackClient;
        _httpClient = httpClient ?? SharedHttpClient;
    }

    public async Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var sw = Stopwatch.StartNew();
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            errors.Add("GEMINI_API_KEY is not set.");
        }
        else
        {
            var candidateModels = new List<string> { _model };
            foreach (var fb in _fallbackModels)
            {
                if (!candidateModels.Contains(fb, StringComparer.Ordinal))
                {
                    candidateModels.Add(fb);
                }
            }

            var payloadJson = SerializePayload(request);

            foreach (var modelName in candidateModels)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var (response, abortRemainingApiModels) = await InvokeSingleModelAsync(modelName, payloadJson, cancellationToken).ConfigureAwait(false);
                if (response.Success)
                {
                    sw.Stop();
                    return response with { ElapsedSeconds = sw.Elapsed.TotalSeconds };
                }

                if (!string.IsNullOrWhiteSpace(response.Error))
                {
                    errors.Add(response.Error);
                }

                if (abortRemainingApiModels)
                {
                    break;
                }
            }
        }

        if (_fallbackToAgy)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var agyClient = _agyFallbackClient ?? new AgyLlmClient();
            var agyResp = await agyClient.GenerateAsync(request, cancellationToken).ConfigureAwait(false);
            sw.Stop();

            if (agyResp.Success)
            {
                return agyResp with
                {
                    Model = string.IsNullOrWhiteSpace(agyResp.Model) ? "agy-fallback" : agyResp.Model,
                    ElapsedSeconds = sw.Elapsed.TotalSeconds
                };
            }

            errors.Add($"agy CLI fallback failed: {agyResp.Error}");
            return new LlmResponse(false, string.Empty, string.Join("; ", errors), _model, sw.Elapsed.TotalSeconds);
        }

        sw.Stop();
        return new LlmResponse(false, string.Empty, string.Join("; ", errors), _model, sw.Elapsed.TotalSeconds);
    }

    private static string SerializePayload(LlmRequest request)
    {
        var contents = new[]
        {
            new { role = "user", parts = new[] { new { text = request.UserPrompt } } }
        };

        var generationConfig = new
        {
            temperature = 0.2,
            responseMimeType = "application/json"
        };

        if (string.IsNullOrWhiteSpace(request.SystemPrompt))
        {
            return JsonSerializer.Serialize(new { contents, generationConfig });
        }

        return JsonSerializer.Serialize(new
        {
            systemInstruction = new { parts = new[] { new { text = request.SystemPrompt } } },
            contents,
            generationConfig
        });
    }

    private async Task<(LlmResponse Response, bool AbortRemainingApiModels)> InvokeSingleModelAsync(
        string modelName,
        string payloadJson,
        CancellationToken cancellationToken)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(modelName)}:generateContent?key={Uri.EscapeDataString(_apiKey)}";

        try
        {
            using var content = new StringContent(payloadJson, Encoding.UTF8, "application/json");
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
            httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;
                var abortApi = statusCode is 401 or 403;
                return (new LlmResponse(false, string.Empty, $"Gemini API HTTP {statusCode} ({modelName}): {body}", modelName), abortApi);
            }

            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            {
                return (new LlmResponse(false, string.Empty, $"No candidates returned from Gemini API ({modelName}).", modelName), false);
            }

            if (!candidates[0].TryGetProperty("content", out var candidateContent) ||
                !candidateContent.TryGetProperty("parts", out var parts) ||
                parts.ValueKind != JsonValueKind.Array)
            {
                return (new LlmResponse(false, string.Empty, $"No content parts returned from Gemini API ({modelName}).", modelName), false);
            }

            var sb = new StringBuilder();
            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var textProp))
                {
                    sb.Append(textProp.GetString());
                }
            }

            var text = sb.ToString();
            if (string.IsNullOrWhiteSpace(text))
            {
                return (new LlmResponse(false, string.Empty, $"Empty text returned from Gemini API ({modelName}).", modelName), false);
            }

            return (new LlmResponse(true, text, null, modelName), false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return (new LlmResponse(false, string.Empty, $"Gemini API request failed ({modelName}): {ex.Message}", modelName), false);
        }
    }

    public static string? NormalizeApiKey(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return string.Equals(trimmed, "YOUR_GEMINI_API_KEY_HERE", StringComparison.Ordinal)
            ? null
            : trimmed;
    }
}

public static class LlmClientFactory
{
    public const string DefaultProvider = "gemini";

    public static string ResolveEffectiveProvider(string? explicitProvider, WorkspaceLayout? layout = null)
    {
        if (!string.IsNullOrWhiteSpace(explicitProvider))
        {
            return explicitProvider.Trim();
        }

        var configured = layout is not null
            ? DotEnvLoader.ResolveSecret(layout, "LLM_PROVIDER")
            : Environment.GetEnvironmentVariable("LLM_PROVIDER");

        return !string.IsNullOrWhiteSpace(configured)
            ? configured.Trim()
            : DefaultProvider;
    }

    public static ILlmClient Create(
        string provider,
        string? model = null,
        string? stubResponseJson = null,
        WorkspaceLayout? layout = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);

        return provider.Trim().ToLowerInvariant() switch
        {
            "stub" or "mock" or "test" => new StubLlmClient(
                stubResponseJson is not null ? [stubResponseJson] : [],
                string.IsNullOrWhiteSpace(model) ? "stub-model" : model),
            "agy" or "cli" or "antigravity" => new AgyLlmClient(
                model: !string.IsNullOrWhiteSpace(model)
                    ? model
                    : (layout is not null ? DotEnvLoader.ResolveSecret(layout, "AGY_MODEL") : null),
                project: layout is not null ? DotEnvLoader.ResolveSecret(layout, "AGY_PROJECT") : null),
            "gemini" or "api" or "google" => CreateGeminiClient(model, layout),
            _ => throw new ArgumentException($"Unsupported LLM provider '{provider}'. Expected stub, agy, or gemini.", nameof(provider))
        };
    }

    private static GeminiApiLlmClient CreateGeminiClient(string? explicitModel, WorkspaceLayout? layout)
    {
        var apiKey = layout is not null
            ? (GeminiApiLlmClient.NormalizeApiKey(DotEnvLoader.ResolveSecret(layout, "GEMINI_API_KEY"))
               ?? GeminiApiLlmClient.NormalizeApiKey(DotEnvLoader.ResolveSecret(layout, "ASSISTANT_API_KEY")))
            : null;
        var resolvedModel = !string.IsNullOrWhiteSpace(explicitModel)
            ? explicitModel
            : (layout is not null ? DotEnvLoader.ResolveSecret(layout, "GEMINI_MODEL") : null);

        IReadOnlyList<string>? fallbackModels = null;
        var rawFallbacks = layout is not null ? DotEnvLoader.ResolveSecret(layout, "GEMINI_FALLBACK_MODELS") : null;
        if (rawFallbacks is not null)
        {
            fallbackModels = rawFallbacks
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }

        bool? fallbackToAgy = null;
        var rawAgyFallback = layout is not null ? DotEnvLoader.ResolveSecret(layout, "GEMINI_FALLBACK_TO_AGY") : null;
        if (!string.IsNullOrWhiteSpace(rawAgyFallback))
        {
            fallbackToAgy = rawAgyFallback.Trim().ToLowerInvariant() is "1" or "true" or "yes" or "on";
        }

        var agyModel = layout is not null ? DotEnvLoader.ResolveSecret(layout, "AGY_MODEL") : null;
        var agyProject = layout is not null ? DotEnvLoader.ResolveSecret(layout, "AGY_PROJECT") : null;
        var agyFallbackClient = new AgyLlmClient(model: agyModel, project: agyProject);

        return new GeminiApiLlmClient(
            apiKey: apiKey,
            model: resolvedModel,
            fallbackModels: fallbackModels,
            fallbackToAgy: fallbackToAgy,
            agyFallbackClient: agyFallbackClient);
    }
}
