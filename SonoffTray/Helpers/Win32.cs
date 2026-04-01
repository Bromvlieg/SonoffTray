using Microsoft.Win32;

namespace SonoffTray.Helpers
{
    internal static class Win32
    {

        private const string runKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string appName = "SonoffTrayApp";

        public static void SetRunAtLogin(bool enable)
        {
            using var runRegistery = Registry.CurrentUser.OpenSubKey(runKeyPath, writable: true)
                                   ?? Registry.CurrentUser.CreateSubKey(runKeyPath);

            if (runRegistery == null)
            {
                MessageBox.Show($"Failed to find/create registery key `{runKeyPath}`");
                return;
            }

            if (enable)
            {
                string exePath = Application.ExecutablePath;
                runRegistery.SetValue(appName, $"\"{exePath}\"");
                return;
            }

            runRegistery.DeleteValue(appName, throwOnMissingValue: false);
        }

        public static bool IsRunAtLoginEnabled()
        {
            using var runRegistery = Registry.CurrentUser.OpenSubKey(runKeyPath, writable: false);
            if (runRegistery == null)
            {
                MessageBox.Show($"Failed to find/create registery key `{runKeyPath}`");
                return false;
            }

            var value = runRegistery.GetValue(appName) as string;
            return !string.IsNullOrWhiteSpace(value);
        }
    }
}
