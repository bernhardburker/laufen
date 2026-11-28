using Laufen.Infrastructure;
using NUnit.Framework;

namespace Laufen.Tests;

internal static class TestWorkspaceHelper
{
    private static readonly Lock SyncLock = new();
    private static readonly HashSet<string> ExcludedRuntimeFiles = new(StringComparer.Ordinal)
    {
        "calendar_events.json",
        "telegram_state.json",
        "decision_trace.jsonl"
    };

    private static WorkspaceLayout? _cachedFixtureLayout;

    public static WorkspaceLayout GetRepositoryLayout() =>
        WorkspaceLayout.DiscoverFrom(AppContext.BaseDirectory);

    public static WorkspaceLayout GetFixtureLayout()
    {
        lock (SyncLock)
        {
            if (_cachedFixtureLayout is not null && Directory.Exists(_cachedFixtureLayout.RootDirectory))
            {
                return _cachedFixtureLayout;
            }

            var repo = GetRepositoryLayout();
            var tempRoot = Path.Combine(Path.GetTempPath(), $"laufen-test-ws-{Guid.NewGuid():N}");
            var destAthletes = Path.Combine(tempRoot, "athletes");

            CopyDirectoryFiltered(repo.AthletesDirectory, destAthletes);

            var fixturesAthletes = Path.Combine(repo.RootDirectory, "dotnet", "tests", "Laufen.Tests", "Fixtures");
            if (Directory.Exists(fixturesAthletes))
            {
                OverlayDirectory(fixturesAthletes, destAthletes);
            }

            _cachedFixtureLayout = WorkspaceLayout.FromRoot(tempRoot);
            return _cachedFixtureLayout;
        }
    }

    internal static void Cleanup()
    {
        lock (SyncLock)
        {
            if (_cachedFixtureLayout is null)
            {
                return;
            }

            var root = _cachedFixtureLayout.RootDirectory;
            _cachedFixtureLayout = null;

            if (!Directory.Exists(root))
            {
                return;
            }

            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    private static void CopyDirectoryFiltered(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (var filePath in Directory.GetFiles(sourceDir))
        {
            var fileName = Path.GetFileName(filePath);
            if (ExcludedRuntimeFiles.Contains(fileName))
            {
                continue;
            }

            File.Copy(filePath, Path.Combine(destDir, fileName), overwrite: true);
        }

        foreach (var subDirPath in Directory.GetDirectories(sourceDir))
        {
            var dirName = Path.GetFileName(subDirPath);
            if (string.Equals(dirName, "streams", StringComparison.Ordinal))
            {
                continue;
            }

            CopyDirectoryFiltered(subDirPath, Path.Combine(destDir, dirName));
        }
    }

    private static void OverlayDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (var filePath in Directory.GetFiles(sourceDir))
        {
            var fileName = Path.GetFileName(filePath);
            File.Copy(filePath, Path.Combine(destDir, fileName), overwrite: true);
        }

        foreach (var subDirPath in Directory.GetDirectories(sourceDir))
        {
            var dirName = Path.GetFileName(subDirPath);
            OverlayDirectory(subDirPath, Path.Combine(destDir, dirName));
        }
    }
}

[SetUpFixture]
public sealed class TestWorkspaceLifecycle
{
    [OneTimeTearDown]
    public void CleanupFixtureWorkspace() => TestWorkspaceHelper.Cleanup();
}
