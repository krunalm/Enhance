using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Xunit;

// WPF allows one Application per process, and it belongs to one thread
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Enhance.UI.Tests
{
    /// <summary>
    /// Runs tests on a thread that is set up like the one in the real application
    /// </summary>
    internal static class UiThread
    {
        private static readonly Lazy<Dispatcher> dispatcher = new Lazy<Dispatcher>(Start);

        public static void Run(Func<Task> test)
        {
            var task = dispatcher.Value.InvokeAsync(test).Task.Unwrap();
            if (!((IAsyncResult)task).AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(30)))
                throw new TimeoutException("The test did not finish");
            task.GetAwaiter().GetResult();
        }

        public static async Task WaitFor(Func<bool> condition, string description)
        {
            for (var i = 0; i < 200; i++)
            {
                if (condition()) return;
                await Task.Delay(50);
            }
            throw new TimeoutException("Timed out waiting for: " + description);
        }

        private static Dispatcher Start()
        {
            var started = new TaskCompletionSource<Dispatcher>();
            var thread = new Thread(() =>
            {
                Application.ResourceAssembly = typeof(App).Assembly;
                new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                started.SetResult(Dispatcher.CurrentDispatcher);
                Dispatcher.Run();
            }) { IsBackground = true };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            return started.Task.Result;
        }
    }
}
