using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace Qwic
{
    static class Program
    {
        public static NotifyIcon TrayIcon;
        public static AppSettings Settings = new AppSettings();
        public static WallpaperManager WallpaperMgr;
        public static GlobalHook KeyboardHook;
        private static readonly object LogSync = new object();
        
        public static System.Windows.Application WpfApp;
        public static OverlayWindow OverlayWnd;

        [STAThread]
        static void Main()
        {
            WpfApp = new System.Windows.Application();
            WpfApp.ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            LoadSettings();

            WallpaperMgr = new WallpaperManager();
            // If launched with -testlock, attempt to force a lock-screen update using
            // a known test image under the project folder. This is only for local
            // verification and will not run in normal usage.
            try
            {
                var cmdArgs = Environment.GetCommandLineArgs();
                if (cmdArgs.Contains("-testlock"))
                {
                    string testImage = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temp_test_image", "test.png");
                    if (File.Exists(testImage))
                    {
                        WallpaperMgr.ForceSetLockScreen(testImage);
                    }
                    else
                    {
                        LogError("TestLock", new FileNotFoundException("Test image not found", testImage));
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("TestLockInvoker", ex);
            }
            KeyboardHook = new GlobalHook();
            try
            {
                KeyboardHook.Install();
            }
            catch (Exception ex)
            {
                LogError("KeyboardHook.Install", ex);
                MessageBox.Show(
                    "Qwic could not register global hotkeys. You can still use the tray app and settings window.",
                    "Qwic",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            TrayIcon = new NotifyIcon()
            {
                Icon = Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location),
                ContextMenu = new ContextMenu(new MenuItem[] {
                    new MenuItem("Settings...", ShowSettings),
                    new MenuItem("-"),
                    new MenuItem("Exit", (s, e) => ExitApp())
                }),
                Visible = true,
                Text = "Qwic - Background Wallpaper Changer"
            };

            TrayIcon.DoubleClick += ShowSettings;

            UpdateOverlay();

            bool isBackground = Environment.GetCommandLineArgs().Contains("-background");
            if (!isBackground) {
                PremiumUI.ShowWindow();
            }

            WpfApp.Run();
        }

        public static void UpdateOverlay()
        {
            WpfApp.Dispatcher.Invoke(() => {
                if (Settings.EnableDotsOverlay)
                {
                    if (OverlayWnd == null) {
                        OverlayWnd = new OverlayWindow();
                        OverlayWnd.Show();
                    } else {
                        OverlayWnd.UpdatePosition();
                    }
                }
                else
                {
                    if (OverlayWnd != null) {
                        OverlayWnd.Close();
                        OverlayWnd = null;
                    }
                }
            });
        }

        private static void ShowSettings(object sender, EventArgs e)
        {
            PremiumUI.ShowWindow();
        }

        private static void TestLockScreen()
        {
            try
            {
                Settings.ChangeLockScreen = true;
                SaveSettings();
                
                // Create a minimal test PNG
                byte[] pngBytes = Convert.FromBase64String(
                    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGNgYAAAAAMAASsJTYQAAAAASUVORK5CYII=");
                string testImagePath = Path.Combine(Path.GetTempPath(), "qwic_test.png");
                File.WriteAllBytes(testImagePath, pngBytes);
                
                LogError("TestLockScreen", new Exception("Starting lock-screen test with image: " + testImagePath));
                WallpaperMgr.TestLockScreen(testImagePath);
                System.Threading.Thread.Sleep(1000);
                LogError("TestLockScreen", new Exception("Lock-screen test completed. Check if lock screen image changed."));
            }
            catch (Exception ex)
            {
                LogError("TestLockScreen", ex);
            }
        }

        public static void ShowNotification()
        {
            if (TrayIcon != null)
            {
                TrayIcon.ShowBalloonTip(3000, "Qwic is running", "Qwic is minimized to the system tray. Use Space + Arrows on Desktop to change wallpaper.", ToolTipIcon.Info);
            }
        }

        public static void ExitApp()
        {
            if (KeyboardHook != null)
            {
                KeyboardHook.Uninstall();
            }
            if (TrayIcon != null)
            {
                TrayIcon.Visible = false;
                TrayIcon.Dispose();
                TrayIcon = null;
            }
            if (OverlayWnd != null)
            {
                OverlayWnd.Close();
            }
            WpfApp.Shutdown();
        }

        public static void LoadSettings()
        {
            try
            {
                string settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QwicSettings.txt");
                if (File.Exists(settingsPath))
                {
                    string[] lines = File.ReadAllLines(settingsPath);
                    if (lines.Length >= 2)
                    {
                        Settings.WallpaperFolder = lines[0];
                        bool cl;
                        bool.TryParse(lines[1], out cl);
                        Settings.ChangeLockScreen = cl;
                    }
                    if (lines.Length >= 4)
                    {
                        bool dots;
                        bool.TryParse(lines[2], out dots);
                        Settings.EnableDotsOverlay = dots;
                        Settings.DotsPosition = lines[3];
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("LoadSettings", ex);
            }
        }

        public static void SaveSettings()
        {
            try
            {
                string settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QwicSettings.txt");
                File.WriteAllLines(settingsPath, new string[] { 
                    Settings.WallpaperFolder ?? "", 
                    Settings.ChangeLockScreen.ToString(),
                    Settings.EnableDotsOverlay.ToString(),
                    Settings.DotsPosition ?? "Right"
                });
            }
            catch (Exception ex)
            {
                LogError("SaveSettings", ex);
            }
        }

        public static bool IsAutoStartEnabled()
        {
            try {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false)) {
                    return key.GetValue("QwicWallpaper") != null;
                }
            } catch (Exception ex) {
                LogError("IsAutoStartEnabled", ex);
                return false;
            }
        }

        public static void SetAutoStart(bool enable)
        {
            try {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true)) {
                    if (enable) {
                        string exePath = "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\" -background";
                        key.SetValue("QwicWallpaper", exePath);
                    } else {
                        key.DeleteValue("QwicWallpaper", false);
                    }
                }
            } catch (Exception ex) {
                LogError("SetAutoStart", ex);
            }
        }

        internal static void LogError(string context, Exception ex)
        {
            try
            {
                string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Qwic");
                Directory.CreateDirectory(logDir);
                string logPath = Path.Combine(logDir, "Qwic.log");
                string entry = string.Format("{0:O} [{1}] {2}{3}", DateTime.UtcNow, context, ex, Environment.NewLine);

                lock (LogSync)
                {
                    File.AppendAllText(logPath, entry);
                }
            }
            catch
            {
                // Logging must never crash the app.
            }
        }
    }

    public class AppSettings
    {
        public string WallpaperFolder { get; set; }
        public bool ChangeLockScreen { get; set; }
        public bool EnableDotsOverlay { get; set; }
        public string DotsPosition { get; set; }

        public AppSettings()
        {
            WallpaperFolder = "";
            ChangeLockScreen = false;
            EnableDotsOverlay = true;
            DotsPosition = "Right";
        }
    }
}
