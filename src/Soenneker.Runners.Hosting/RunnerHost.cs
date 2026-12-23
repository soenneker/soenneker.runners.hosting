using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Runners.Hosting;

/// <summary>Shared console lifecycle for one-shot runners.</summary>
public static class RunnerHost
{
    /// <summary>Runs a console host with Ctrl+C cancellation and flushes Serilog on exit.</summary>
    public static async Task Run(Func<CancellationToken, Task> run)
    {
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += Cancel;
        try
        {
            await run(cancellation.Token).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            Log.Error(exception, "Stopped program because of exception");
            throw;
        }
        finally
        {
            Console.CancelKeyPress -= Cancel;
            await Log.CloseAndFlushAsync().ConfigureAwait(false);
        }

        void Cancel(object? sender, ConsoleCancelEventArgs args)
        {
            args.Cancel = true;
            cancellation.Cancel();
        }
    }

    /// <summary>Records the process exit code, using -1 when the runner stopped before reporting a result.</summary>
    public static Task Stop(int? exitCode, Microsoft.Extensions.Logging.ILogger? logger = null)
    {
        if (logger?.IsEnabled(LogLevel.Debug) == true)
            logger.LogDebug("Exiting with return code: {exitCode}", exitCode);

        Environment.ExitCode = exitCode.GetValueOrDefault(-1);
        return Task.CompletedTask;
    }
}
