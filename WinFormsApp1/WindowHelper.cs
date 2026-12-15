using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Napominator
{







    using System;
    using System.Collections.Generic;
    using System.Runtime.InteropServices;
    using System.Text;

    public static class WindowHelper
    {
        private const int GWL_EXSTYLE = -20;
        private const int GW_OWNER = 4;

        private const long WS_EX_TOOLWINDOW = 0x00000080L;
        private const long WS_EX_APPWINDOW = 0x00040000L;

        // DWMWA_CLOAKED
        private const int DWMWA_CLOAKED = 14;

        private static readonly HashSet<string> ExcludedTitles =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
            "Program Manager",
            "Microsoft Text Input Application"
            };

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(
            EnumWindowsProc callback, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hWnd, int uCmd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(
            IntPtr hWnd, StringBuilder text, int maxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(
            IntPtr hWnd, StringBuilder className, int maxCount);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(
            IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr64(
            IntPtr hWnd, int nIndex);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(
            IntPtr hWnd,
            int dwAttribute,
            out int pvAttribute,
            int cbAttribute);

        private delegate bool EnumWindowsProc(
            IntPtr hWnd, IntPtr lParam);

        private static long GetExtendedStyle(IntPtr hWnd)
        {
            IntPtr result = IntPtr.Size == 8
                ? GetWindowLongPtr64(hWnd, GWL_EXSTYLE)
                : new IntPtr(GetWindowLong32(hWnd, GWL_EXSTYLE));

            return result.ToInt64();
        }

        private static bool IsCloaked(IntPtr hWnd)
        {
            int cloaked;

            // Если DWM не поддерживает проверку, не исключаем окно
            // только на основании ошибки этого вызова.
            return DwmGetWindowAttribute(
                hWnd,
                DWMWA_CLOAKED,
                out cloaked,
                sizeof(int)) == 0 && cloaked != 0;
        }

        public static List<string> GetNonMinimizedWindowNames()
        {
            var windows = new List<string>();

            EnumWindows((hWnd, lParam) =>
            {
                if (!IsWindowVisible(hWnd) || IsIconic(hWnd))
                    return true;

                if (IsCloaked(hWnd))
                    return true;

                var className = new StringBuilder(256);
                GetClassName(hWnd, className, className.Capacity);

                string cls = className.ToString();

                // Окна оболочки рабочего стола Windows
                if (cls == "Progman" || cls == "WorkerW")
                    return true;

                var title = new StringBuilder(512);
                GetWindowText(hWnd, title, title.Capacity);

                string name = title.ToString().Trim();

                if (string.IsNullOrWhiteSpace(name))
                    return true;

                // Исключаем известные системные окна
                if (ExcludedTitles.Contains(name))
                    return true;

                long exStyle = GetExtendedStyle(hWnd);

                // Вспомогательные окна, не предназначенные
                // для отображения как отдельные окна приложений
                if ((exStyle & WS_EX_TOOLWINDOW) != 0 &&
                    (exStyle & WS_EX_APPWINDOW) == 0)
                {
                    return true;
                }

                // Исключаем принадлежащие другим окнам диалоги
                // и вспомогательные окна, кроме явных окон приложений
                if (GetWindow(hWnd, GW_OWNER) != IntPtr.Zero &&
                    (exStyle & WS_EX_APPWINDOW) == 0)
                {
                    return true;
                }

                windows.Add(name);
                return true;
            }, IntPtr.Zero);

            return windows;
        }
    }








}
