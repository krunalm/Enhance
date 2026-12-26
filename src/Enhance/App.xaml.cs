using System.Windows;
using Autofac;
using Enhance.Logic.Services;
using Phoenix;
using Phoenix.Frames;
using Phoenix.Extensions.Autofac;

namespace Enhance
{
    public partial class App
    {
        static App()
        {
            // Phoenix relies on the UI thread running its work in the order it was queued. From .NET 4.5, work queued
            // during startup gets a higher priority and can overtake, which leaves the app on "Loading..." for good.
            BaseCompatibilityPreferences.FlowDispatcherSynchronizationContextPriority = false;
        }

        protected override void ConfigurePhoenixHostBuilder(IPhoenixHostBuilder hostBuilder)
        {
            hostBuilder.SetNavigationFrameFactory(() => new TransitionNavigationFrame { Background = null});
        }

        protected override void ConfigureContainer(ContainerBuilder containerBuilder)
        {
            GetType().Assembly.RegisterControllers(containerBuilder);
            containerBuilder.RegisterType<ScannerService>().AsImplementedInterfaces();
        }

        protected override Window CreateShell()
        {
            return new Shell();
        }
    }
}
