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

        private void SetLockScreenPowerShell(string imagePath)
        {
            try
            {
                string escapedImagePath = imagePath.Replace("'", "''");
                string psCode = string.Format(@"
Add-Type -AssemblyName System.Runtime.WindowsRuntime | Out-Null
$StorageFile = [Type]::GetType('Windows.Storage.StorageFile, Windows, ContentType=WindowsRuntime')
$SettingsParam = [Type]::GetType('Windows.System.UserProfile.UserProfilePersonalizationSettings, Windows, ContentType=WindowsRuntime')

$imagePath = '{0}'
$fileTask = $StorageFile::GetFileFromPathAsync($imagePath)

$asTaskMethods = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {{ $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 }}
$asTaskMethod = `$null
foreach ($m in $asTaskMethods) {{ if ($m.IsGenericMethodDefinition) {{ $asTaskMethod = $m; break; }} }}

$genericAsTask = $asTaskMethod.MakeGenericMethod($StorageFile)
$task = $genericAsTask.Invoke(`$null, @($fileTask))
$task.Wait()
$file = $task.GetType().GetProperty('Result').GetValue($task)

$currentSettings = $SettingsParam::Current
$setTask = $currentSettings.TrySetLockScreenImageAsync($file)

$genericAsTask2 = $asTaskMethod.MakeGenericMethod([bool])
$task2 = $genericAsTask2.Invoke(`$null, @($setTask))
$task2.Wait()
", escapedImagePath);
                var psCodeBytes = System.Text.Encoding.Unicode.GetBytes(psCode);
                var psCodeBase64 = Convert.ToBase64String(psCodeBytes);

                var proc = new System.Diagnostics.Process();
                proc.StartInfo.FileName = "powershell.exe";
                proc.StartInfo.Arguments = string.Format("-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -EncodedCommand {0}", psCodeBase64);
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.CreateNoWindow = true; 
                proc.Start();
            }
            catch (Exception ex)
            {
                Program.LogError("SetLockScreenPowerShell", ex);
            }
        }
    }
}
