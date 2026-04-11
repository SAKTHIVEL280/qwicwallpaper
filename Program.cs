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
            KeyboardHook = new GlobalHook();
            KeyboardHook.Install();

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

        public static void ShowNotification()
        {
            TrayIcon.ShowBalloonTip(3000, "Qwic is running", "Qwic is minimized to the system tray. Use Space + Arrows on Desktop to change wallpaper.", ToolTipIcon.Info);
        }

        public static void ExitApp()
        {
            KeyboardHook.Uninstall();
            TrayIcon.Visible = false;
            if (OverlayWnd != null) OverlayWnd.Close();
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
            catch { }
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
            catch { }
        }

        public static bool IsAutoStartEnabled()
        {
            try {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false)) {
                    return key.GetValue("QwicWallpaper") != null;
                }
            } catch { return false; }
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
            } catch { }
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
