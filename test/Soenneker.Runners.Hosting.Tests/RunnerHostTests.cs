namespace Soenneker.Runners.Hosting.Tests;

public sealed class RunnerHostTests
{
    [Test]
    public async System.Threading.Tasks.Task Supplies_cancellable_token()
    {
        bool cancellable = false;
        await RunnerHost.Run(token =>
        {
            cancellable = token.CanBeCanceled;
            return System.Threading.Tasks.Task.CompletedTask;
        });
        await Assert.That(cancellable).IsTrue();
    }
}
