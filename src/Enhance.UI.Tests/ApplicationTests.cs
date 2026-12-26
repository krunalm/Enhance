using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Automation;
using Xunit;

namespace Enhance.UI.Tests
{
    /// <summary>
    /// Drives the real application, to check that the screens open and are bound correctly
    /// </summary>
    public class ApplicationTests : IDisposable
    {
        private readonly Process process;
        private readonly AutomationElement window;

        public ApplicationTests()
        {
            // Not the location of the assembly, which is a copy that the test runner made of that file alone
            process = Process.Start(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Enhance.exe"));
            window = WaitFor(() =>
            {
                if (process.HasExited)
                    throw new InvalidOperationException("The application exited with code " + process.ExitCode);
                process.Refresh();
                return process.MainWindowHandle == IntPtr.Zero ? null : AutomationElement.FromHandle(process.MainWindowHandle);
            }, "the main window");
        }

        public void Dispose()
        {
            if (!process.HasExited)
            {
                process.Kill();
                process.WaitForExit();
            }
            process.Dispose();
        }

        [Fact]
        public void ManageDocuments_ListsDrivesAndTheirFolders()
        {
            OpenScreen(2);

            var systemDrive = Path.GetPathRoot(Environment.SystemDirectory);
            var drive = WaitFor(() => FindTreeItem(systemDrive), "the system drive");
            WaitFor(() => IsExpandable(drive) ? drive : null, "the folders to load");
            ((ExpandCollapsePattern)drive.GetCurrentPattern(ExpandCollapsePattern.Pattern)).Expand();

            WaitFor(() => FindTreeItem("Windows"), "the Windows folder");
        }

        [Fact]
        public void ScanScreens_OpenAndGoBack()
        {
            // Whether there is a scanner depends on the computer, but the screens must open regardless
            foreach (var tile in new[] { 0, 1 })
            {
                OpenScreen(tile);
                var back = WaitFor(() => Find(AutomationElement.AutomationIdProperty, "BackHomeButton"), "the back button");
                Assert.NotNull(WaitFor(() => Find(AutomationElement.AutomationIdProperty, "Scan"), "the scan button"));
                Invoke(back);
                WaitFor(() => Find(AutomationElement.AutomationIdProperty, "BackHomeButton") == null ? window : null, "the home screen");
            }
        }

        private void OpenScreen(int tile)
        {
            var tiles = WaitFor(() =>
            {
                var buttons = window.FindAll(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.ClassNameProperty, "Button")).Cast<AutomationElement>()
                    .Where(b => b.Current.BoundingRectangle.Width > 150).OrderBy(b => b.Current.BoundingRectangle.X).ToList();
                return buttons.Count == 3 && buttons.All(b => b.Current.IsEnabled) ? buttons : null;
            }, "the home screen tiles");
            Invoke(tiles[tile]);
        }

        private AutomationElement Find(AutomationProperty property, object value)
        {
            return window.FindFirst(TreeScope.Descendants, new PropertyCondition(property, value));
        }

        private AutomationElement FindTreeItem(string name)
        {
            var text = window.FindFirst(TreeScope.Descendants, new AndCondition(
                new PropertyCondition(AutomationElement.NameProperty, name),
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text)));
            return text == null ? null : TreeWalker.ControlViewWalker.GetParent(text);
        }

        private static bool IsExpandable(AutomationElement item)
        {
            return ((ExpandCollapsePattern)item.GetCurrentPattern(ExpandCollapsePattern.Pattern))
                .Current.ExpandCollapseState != ExpandCollapseState.LeafNode;
        }

        private static void Invoke(AutomationElement button)
        {
            ((InvokePattern)button.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
        }

        private string Describe()
        {
            if (process.HasExited) return "The application exited with code " + process.ExitCode;
            if (window == null) return "There is no window";

            var elements = window.FindAll(TreeScope.Subtree, Condition.TrueCondition).Cast<AutomationElement>()
                .Select(e => string.Format("{0} '{1}' {2} enabled={3}", e.Current.ClassName, e.Current.Name,
                                           e.Current.BoundingRectangle, e.Current.IsEnabled));
            return "On screen:" + Environment.NewLine + string.Join(Environment.NewLine, elements);
        }

        private T WaitFor<T>(Func<T> find, string description) where T : class
        {
            for (var i = 0; i < 150; i++)
            {
                var result = find();
                if (result != null) return result;
                Thread.Sleep(100);
            }
            throw new TimeoutException("Timed out waiting for " + description + ". " + Describe());
        }
    }
}
