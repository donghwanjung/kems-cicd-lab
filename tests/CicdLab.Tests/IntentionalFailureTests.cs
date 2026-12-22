namespace CicdLab.Tests;

// Lab only: this test fails on purpose to verify that a failing check blocks the PR merge.
// Do not merge. Delete this file/branch after the experiment.
public class IntentionalFailureTests
{
    [Fact]
    public void ThisTestFailsOnPurpose()
    {
        Assert.Fail("Intentional failure for the CI/CD lab (CR-90002).");
    }
}
