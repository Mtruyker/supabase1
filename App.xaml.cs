using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Threading;

namespace ServiceCenter
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            Trace("OnStartup: begin");
            base.OnStartup(e);
            Trace("OnStartup: after base");

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            Trace("OnStartup: handlers attached");

            try
            {
                var window = new MainWindow();
                Trace("OnStartup: MainWindow created");

                MainWindow = window;
                window.Show();
                Trace("OnStartup: MainWindow shown");

                window.Activate();
                Trace("OnStartup: MainWindow activated");
            }
            catch (Exception ex)
            {
                LogStartupError(ex.ToString());
                MessageBox.Show($"Критическая ошибка старта:\n{ex}\n\nЛог: startup-error.log", "Startup error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(-1);
            }
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            LogStartupError("DispatcherUnhandledException:\n" + e.Exception);
            MessageBox.Show($"Необработанная ошибка UI:\n{e.Exception}\n\nЛог: startup-error.log", "UI error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            LogStartupError("CurrentDomain.UnhandledException:\n" + (ex?.ToString() ?? e.ExceptionObject?.ToString()));
        }

        private static void LogStartupError(string message)
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup-error.log");
                File.AppendAllText(path,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n{message}\n-------------------------\n",
                    Encoding.UTF8);
            }
            catch
            {
            }
        }

        private static void Trace(string message)
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup-trace.log");
                File.AppendAllText(path,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\n",
                    Encoding.UTF8);
            }
            catch
            {
            }
        }
    }
}
