using NUnit.Framework;

namespace SauceDemoTests.Support;

/// <summary>
/// Simple step logger for tests. Writes to the console during `dotnet test`
/// so the test flow is readable without digging through Playwright logs.
/// </summary>
public static class TestLog
{
    public static void Step(string message) => Write("STEP", message);

    public static void Info(string message) => Write("INFO", message);

    public static void Warn(string message) => Write("WARN", message);

    public static void Result(string testName, string status) =>
        Write("RESULT", $"{testName} -> {status}");

    private static void Write(string level, string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {level,-6} {message}";
        TestContext.Progress.WriteLine(line);
    }
}
