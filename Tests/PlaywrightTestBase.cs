using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using SauceDemoTests.Support;

namespace SauceDemoTests.Tests;

/// <summary>
/// Shared base for all UI tests: logs test start, result, and failure reason.
/// </summary>
public abstract class PlaywrightTestBase : PageTest
{
    [SetUp]
    public void LogTestStart()
    {
        TestLog.Info($"Starting test: {TestContext.CurrentContext.Test.Name}");
    }

    [TearDown]
    public void LogTestResult()
    {
        var result = TestContext.CurrentContext.Result;
        var name = TestContext.CurrentContext.Test.Name;
        TestLog.Result(name, result.Outcome.Status.ToString());

        if (result.Outcome.Status == TestStatus.Failed)
        {
            // Playwright appends a long call log; keep only the first line in the step log.
            var firstLine = result.Message?.Split('\n').FirstOrDefault() ?? "no message";
            TestLog.Warn($"Reason: {firstLine}");
        }
    }
}
