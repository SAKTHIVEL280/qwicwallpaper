using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace Qwic
{
    public class WallpaperManager
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        const int SPI_SETDESKWALLPAPER = 20;
        const int SPIF_UPDATEINIFILE = 0x01;
        const int SPIF_SENDWININICHANGE = 0x02;

        private List<string> _images = new List<string>();
        private int _currentIndex = -1;
        private readonly object _syncRoot = new object();

        public event Action<int, int> IndexChanged;
        public event Action<List<string>> ImagesLoaded;

        public List<string> Images
        {
            get
            {
                lock (_syncRoot)
                {
                    return new List<string>(_images);
                }
            }
        }

        public int CurrentIndex
        {
            get
            {
                lock (_syncRoot)
                {
                    return _currentIndex;
                }
            }
        }

        public WallpaperManager()
        {
            if (!string.IsNullOrEmpty(Program.Settings.WallpaperFolder))
                ReloadImages(Program.Settings.WallpaperFolder);
        }

        public void ReloadImages(string folderPath)
        {
            List<string> files = new List<string>();
            if (Directory.Exists(folderPath))
            {
                files = Directory.GetFiles(folderPath, "*.*")
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || 
                                f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) || 
                                f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }

            List<string> snapshot;
            lock (_syncRoot)
            {
                _images.Clear();
                _images.AddRange(files);
                _currentIndex = -1;
                snapshot = new List<string>(_images);
            }

            if (ImagesLoaded != null) ImagesLoaded(snapshot);
        }

        public void SetImageAbsolute(int index) {
            string imagePath;
            int currentIndex;
            int total;

            lock (_syncRoot)
            {
                if (index < 0 || index >= _images.Count)
                {
                    return;
                }

                _currentIndex = index;
                currentIndex = _currentIndex;
                total = _images.Count;
                imagePath = _images[_currentIndex];
            }

            System.Threading.Tasks.Task.Run(() => SetWallpaper(imagePath));
            if (IndexChanged != null) IndexChanged(currentIndex, total);
        }

        // Exposed for local testing to force a lock-screen update for a given image path.
        public void ForceSetLockScreen(string imagePath)
        {
            try
            {
                SetLockScreenPowerShell(imagePath);
            }
            catch (Exception ex)
            {
                Program.LogError("ForceSetLockScreen", ex);
            }
        }

        public void NextImage()
        {
            string imagePath;
            int currentIndex;
            int total;

            lock (_syncRoot)
            {
                if (_images.Count == 0)
                {
                    return;
                }

                _currentIndex++;
                if (_currentIndex >= _images.Count) _currentIndex = 0;
                currentIndex = _currentIndex;
                total = _images.Count;
                imagePath = _images[_currentIndex];
            }

            SetWallpaper(imagePath);
            if (IndexChanged != null) IndexChanged(currentIndex, total);
        }

        public void PreviousImage()
        {
            string imagePath;
            int currentIndex;
            int total;

            lock (_syncRoot)
            {
                if (_images.Count == 0)
                {
                    return;
                }

                _currentIndex--;
                if (_currentIndex < 0) _currentIndex = _images.Count - 1;
                currentIndex = _currentIndex;
                total = _images.Count;
                imagePath = _images[_currentIndex];
            }

            SetWallpaper(imagePath);
            if (IndexChanged != null) IndexChanged(currentIndex, total);
        }

        private void SetWallpaper(string imagePath)
        {
            // Desktop
            SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, imagePath, SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);

            // Lock Screen
            if (Program.Settings.ChangeLockScreen)
            {
                SetLockScreenPowerShell(imagePath);
            }
        }

        public void TestLockScreen(string imagePath)
        {
            SetLockScreenPowerShell(imagePath);
        }

        private void SetLockScreenPowerShell(string imagePath)
        {
            try
            {
                string tempFolder = Path.Combine(Path.GetTempPath(), "QwicLockScreen");
                Directory.CreateDirectory(tempFolder);

                string uniqueTempImagePath = Path.Combine(
                    tempFolder,
                    Guid.NewGuid().ToString("N") + Path.GetExtension(imagePath));

                File.Copy(imagePath, uniqueTempImagePath, true);

                string escapedImagePath = uniqueTempImagePath.Replace("'", "''");
                string psCode =
"Set-StrictMode -Version Latest\n" +
"$ErrorActionPreference = 'Stop'\n" +
"try {\n" +
"  Add-Type -AssemblyName System.Runtime.WindowsRuntime | Out-Null\n" +
"  $StorageFile = [Type]::GetType('Windows.Storage.StorageFile, Windows, ContentType=WindowsRuntime')\n" +
"  $SettingsParam = [Type]::GetType('Windows.System.UserProfile.UserProfilePersonalizationSettings, Windows, ContentType=WindowsRuntime')\n" +
"  $imagePath = '" + escapedImagePath + "'\n" +
"  $fileTask = $StorageFile::GetFileFromPathAsync($imagePath)\n" +
"  $asTaskMethods = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 }\n" +
"  $asTaskMethod = $null\n" +
"  foreach ($m in $asTaskMethods) { if ($m.IsGenericMethodDefinition) { $asTaskMethod = $m; break; } }\n" +
"  $genericAsTask = $asTaskMethod.MakeGenericMethod($StorageFile)\n" +
"  $task = $genericAsTask.Invoke($null, @($fileTask))\n" +
"  $task.Wait()\n" +
"  $file = $task.GetType().GetProperty('Result').GetValue($task)\n" +
"  $currentSettings = $SettingsParam::Current\n" +
"  $setTask = $currentSettings.TrySetLockScreenImageAsync($file)\n" +
"  $genericAsTask2 = $asTaskMethod.MakeGenericMethod([bool])\n" +
"  $task2 = $genericAsTask2.Invoke($null, @($setTask))\n" +
"  $task2.Wait()\n" +
"  $result = $task2.GetType().GetProperty('Result').GetValue($task2)\n" +
"  if ($result) { exit 0 } else { exit 2 }\n" +
"} catch { Write-Host $_.Exception.Message; exit 3 }\n";
                var psCodeBytes = System.Text.Encoding.Unicode.GetBytes(psCode);
                var psCodeBase64 = Convert.ToBase64String(psCodeBytes);

                var proc = new System.Diagnostics.Process();
                proc.StartInfo.FileName = "powershell.exe";
                proc.StartInfo.Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -EncodedCommand " + psCodeBase64;
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.CreateNoWindow = true; 
                proc.StartInfo.RedirectStandardError = true;
                proc.StartInfo.RedirectStandardOutput = true;
                proc.Start();

                string stderr = proc.StandardError.ReadToEnd();
                string stdout = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();

                if (proc.ExitCode == 0)
                {
                    Program.LogError("SetLockScreenPowerShell", new Exception("Lock screen update succeeded (exit code 0)"));
                }
                else if (proc.ExitCode == 2)
                {
                    Program.LogError("SetLockScreenPowerShell", new Exception("TrySetLockScreenImageAsync returned false (exit code 2). Possible causes: policy restriction, unsupported image format, or API limitation. stdout: " + stdout + " stderr: " + stderr));
                }
                else if (proc.ExitCode == 3)
                {
                    Program.LogError("SetLockScreenPowerShell", new Exception("PowerShell exception (exit code 3): stdout: " + stdout + " stderr: " + stderr));
                }
                else
                {
                    Program.LogError("SetLockScreenPowerShell", new Exception("Lock screen update failed with exit code " + proc.ExitCode + ". stdout: " + stdout + " stderr: " + stderr));
                }
            }
            catch (Exception ex)
            {
                Program.LogError("SetLockScreenPowerShell", ex);
            }
        }
    }
}
