using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Windows;

namespace RaccoonWarehouse.Navigation
{
    public static class WindowManager
    {
        // Cache ONLY normal windows
        private static readonly Dictionary<Type, Window> _windows = new();

        // ==========================
        // NORMAL WINDOWS (HIDE / SHOW)
        // ==========================
        public static void Show<T>(
            WindowSizeType size = WindowSizeType.MediumRectangle,
            Action<T>? init = null)
            where T : Window
        {
            if (_windows.TryGetValue(typeof(T), out var window))
            {
                Restore(window);
                return;
            }

            window = ((App)System.Windows.Application.Current)
                .ServiceProvider.GetRequiredService<T>();

            ApplySize(window, size);
            init?.Invoke((T)window);

            // ❗ NEVER CLOSE → HIDE ONLY
            window.Closing += (s, e) =>
            {
                e.Cancel = true;
                window.Hide();
            };

            _windows[typeof(T)] = window;
            window.Show();
        }

        // ==========================
        // DIALOG WINDOWS (CLOSE)
        // ==========================
        public static void ShowDialog<T>(
            WindowSizeType size = WindowSizeType.MediumRectangle,
            Action<T>? init = null)
            where T : Window
        {
            // Dialogs MUST be fresh
            var scope = ((App)System.Windows.Application.Current)
                .ServiceProvider.CreateScope();

            var window = scope.ServiceProvider.GetRequiredService<T>();

            ApplySize(window, size);
            init?.Invoke(window);

            window.Closed += (_, _) => scope.Dispose();

            window.ShowDialog();
        }

        // ==========================
        // HELPERS
        // ==========================
        private static void Restore(Window window)
        {
            if (!window.IsVisible)
                window.Show();

            if (window.WindowState == WindowState.Minimized)
                window.WindowState = WindowState.Normal;

            window.Activate();
            window.Focus();
        }

        private static void ApplySize(Window window, WindowSizeType size)
        {
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.SizeToContent = SizeToContent.Manual;

            switch (size)
            {
                case WindowSizeType.SmallSquare:
                    window.Width = 600;
                    window.Height = 600;
                    window.WindowState = WindowState.Normal;
                    break;

                case WindowSizeType.MediumRectangle:
                    window.Width = 1000;
                    window.Height = 650;
                    window.WindowState = WindowState.Normal;
                    break;

                case WindowSizeType.LargeRectangle:
                    window.Width = 1200;
                    window.Height = 800;
                    window.WindowState = WindowState.Normal;
                    break;

                case WindowSizeType.FullScreen:
                    window.WindowStyle = WindowStyle.SingleBorderWindow;
                    window.WindowState = WindowState.Maximized;
                    break;

                case WindowSizeType.SmallRectangle:
                    window.Width = 300;
                    window.Height = 260;
                    window.WindowStyle = WindowStyle.SingleBorderWindow;
                    window.WindowState = WindowState.Normal;
                    break;
            }
        }
    }
}
