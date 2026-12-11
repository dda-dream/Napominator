using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Napominator
{

    public static class WindowHelper
    {
        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(
            IntPtr hWnd, StringBuilder text, int maxCount);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        public static List<string> GetNonMinimizedWindowNames()
        {
            var windows = new List<string>();

            EnumWindows((hWnd, lParam) =>
            {
                // Пропускаем невидимые и свернутые окна
                if (!IsWindowVisible(hWnd) || IsIconic(hWnd))
                    return true;

                // Получаем заголовок окна
                var title = new StringBuilder(512);
                GetWindowText(hWnd, title, title.Capacity);

                string name = title.ToString().Trim();

                // Пропускаем окна без заголовка
                if (!string.IsNullOrEmpty(name))
                    windows.Add(name);

                return true; // Продолжить перебор
            }, IntPtr.Zero);

            return windows;
        }
    }

}
