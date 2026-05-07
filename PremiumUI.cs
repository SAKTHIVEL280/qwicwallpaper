using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;

namespace Qwic {
    public static class PremiumUI {
        private static Window _window;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

        public static void ShowWindow() {
            if (_window != null && _window.IsLoaded) {
                _window.Activate();
                return;
            }
            
            string xaml = @"<Window xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" 
        xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml""
        Title=""Qwic Wallpaper"" Width=""560"" SizeToContent=""Height""
        Background=""Transparent""
        WindowStartupLocation=""CenterScreen""
        FontFamily=""Segoe UI Variable Display, Segoe UI, sans-serif"">
    <Window.Resources>
        <Style TargetType=""Button"" x:Key=""Win11Button"">
            <Setter Property=""Background"" Value=""#2D2D2D""/>
            <Setter Property=""Foreground"" Value=""#FFFFFF""/>
            <Setter Property=""BorderThickness"" Value=""1""/>
            <Setter Property=""BorderBrush"" Value=""#333333""/>
            <Setter Property=""Padding"" Value=""16,8""/>
            <Setter Property=""FontSize"" Value=""14""/>
            <Setter Property=""FontFamily"" Value=""Segoe UI Variable Text, Segoe UI, sans-serif""/>
            <Setter Property=""Template"">
                <Setter.Value>
                    <ControlTemplate TargetType=""Button"">
                        <Border Background=""{TemplateBinding Background}"" CornerRadius=""4"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""{TemplateBinding BorderThickness}"">
                            <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center"" Margin=""{TemplateBinding Padding}""/>
                        </Border>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
        <Style TargetType=""Button"" x:Key=""Win11AccentButton"" BasedOn=""{StaticResource Win11Button}"">
            <Setter Property=""Background"" Value=""#4CC2FF""/> 
            <Setter Property=""Foreground"" Value=""#000000""/>
            <Setter Property=""BorderBrush"" Value=""#4CC2FF""/>
            <Setter Property=""FontWeight"" Value=""SemiBold""/>
        </Style>
        <Style TargetType=""CheckBox"" x:Key=""Win11ToggleSwitch"">
            <Setter Property=""Foreground"" Value=""#EEEEEE""/>
            <Setter Property=""FontFamily"" Value=""Segoe UI Variable Text, Segoe UI, sans-serif""/>
            <Setter Property=""FontSize"" Value=""14""/>
            <Setter Property=""Template"">
                <Setter.Value>
                    <ControlTemplate TargetType=""CheckBox"">
                        <StackPanel Orientation=""Horizontal"" Cursor=""Hand"">
                            <Grid Width=""40"" Height=""20"" Margin=""0,0,12,0"">
                                <Border x:Name=""Track"" CornerRadius=""10"" Background=""#333333"" BorderBrush=""#555555"" BorderThickness=""1""/>
                                <Ellipse x:Name=""Thumb"" Width=""12"" Height=""12"" Fill=""#AAAAAA"" HorizontalAlignment=""Left"" Margin=""4,0,0,0""/>
                            </Grid>
                            <ContentPresenter VerticalAlignment=""Center""/>
                        </StackPanel>
                        <ControlTemplate.Triggers>
                            <Trigger Property=""IsChecked"" Value=""True"">
                                <Setter TargetName=""Track"" Property=""Background"" Value=""#4CC2FF""/>
                                <Setter TargetName=""Track"" Property=""BorderThickness"" Value=""0""/>
                                <Setter TargetName=""Thumb"" Property=""Fill"" Value=""#000000""/>
                                <Setter TargetName=""Thumb"" Property=""HorizontalAlignment"" Value=""Right""/>
                                <Setter TargetName=""Thumb"" Property=""Margin"" Value=""0,0,4,0""/>
                                <Setter TargetName=""Thumb"" Property=""Width"" Value=""14""/>
                                <Setter TargetName=""Thumb"" Property=""Height"" Value=""14""/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
    </Window.Resources>
    
    <Window.TaskbarItemInfo>
        <TaskbarItemInfo />
    </Window.TaskbarItemInfo>

    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height=""32""/>
            <RowDefinition Height=""*""/>
        </Grid.RowDefinitions>

        <Grid Grid.Row=""0"" Name=""TitleBar"" Background=""Transparent"">
            <TextBlock Text=""Qwic Wallpaper"" Foreground=""#999999"" FontSize=""12"" 
                       VerticalAlignment=""Center"" Margin=""16,0,0,0"" FontFamily=""Segoe UI Variable Text, Segoe UI""/>
        </Grid>

        <Grid Grid.Row=""1"" Margin=""24,12,24,24"">
            <Grid.RowDefinitions>
                <RowDefinition Height=""Auto""/>
                <RowDefinition Height=""Auto""/>
                <RowDefinition Height=""Auto""/>
                <RowDefinition Height=""Auto""/>
                <RowDefinition Height=""Auto""/>
                <RowDefinition Height=""Auto""/>
            </Grid.RowDefinitions>
            
            <StackPanel Grid.Row=""0"" Margin=""0,0,0,24"">
                <TextBlock Text=""Configuration"" FontSize=""28"" FontWeight=""SemiBold"" Foreground=""#FFFFFF"" Margin=""0,0,0,4""/>
                <TextBlock Text=""Configure once, then use Space + Left/Right Arrow on desktop to change wallpaper."" FontSize=""14"" Foreground=""#A0A0A0"" FontFamily=""Segoe UI Variable Text, Segoe UI"" TextWrapping=""Wrap""/>
            </StackPanel>

            <Border Grid.Row=""1"" Background=""#11FFFFFF"" CornerRadius=""8"" BorderThickness=""1"" BorderBrush=""#1AFFFFFF"" Padding=""16"">
                <StackPanel VerticalAlignment=""Top"">
                    <TextBlock Text=""Folder Source"" FontSize=""12"" FontWeight=""SemiBold"" Foreground=""#CCCCCC"" Margin=""0,0,0,8""/>
                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width=""*""/>
                            <ColumnDefinition Width=""Auto""/>
                        </Grid.ColumnDefinitions>
                        <Border Background=""#191919"" CornerRadius=""4"" BorderThickness=""1"" BorderBrush=""#333333"">
                            <TextBlock Name=""TxtFolder"" Text=""Select a folder..."" Foreground=""#EEEEEE"" VerticalAlignment=""Center"" Margin=""12,8"" FontSize=""14"" FontFamily=""Segoe UI Variable Text, Segoe UI""/>
                        </Border>
                        <Button Name=""BtnBrowse"" Grid.Column=""1"" Margin=""12,0,0,0"" Content=""Browse..."" Style=""{StaticResource Win11Button}"" />
                    </Grid>
                    <TextBlock Text=""Supported formats: JPG, JPEG, PNG, BMP. Images are loaded in alphabetical order."" FontSize=""12"" Foreground=""#9A9A9A"" Margin=""0,10,0,0"" TextWrapping=""Wrap""/>
                    <CheckBox Name=""ChkLockScreen"" Content=""Synchronize with Windows Lock Screen"" Style=""{StaticResource Win11ToggleSwitch}"" Margin=""0,16,0,0""/>
                    <TextBlock Text=""Lock screen updates can be blocked by company or managed Windows policies."" FontSize=""12"" Foreground=""#9A9A9A"" Margin=""0,6,0,0"" TextWrapping=""Wrap""/>
                </StackPanel>
            </Border>

            <Border Grid.Row=""2"" Background=""#11FFFFFF"" CornerRadius=""8"" BorderThickness=""1"" BorderBrush=""#1AFFFFFF"" Padding=""16"" Margin=""0,16,0,0"">
                <StackPanel VerticalAlignment=""Top"">
                    <TextBlock Text=""Desktop Indicator Overlay"" FontSize=""12"" FontWeight=""SemiBold"" Foreground=""#CCCCCC"" Margin=""0,0,0,8""/>
                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width=""*""/>
                            <ColumnDefinition Width=""Auto""/>
                            <ColumnDefinition Width=""Auto""/>
                        </Grid.ColumnDefinitions>
                        <CheckBox Name=""ChkDots"" Content=""Enable floating pagination dots"" Style=""{StaticResource Win11ToggleSwitch}"" VerticalAlignment=""Center""/>
                        
                        <RadioButton Name=""RadLeft"" Grid.Column=""1"" Content=""Left"" Foreground=""#CCCCCC"" Margin=""0,0,16,0"" VerticalAlignment=""Center""/>
                        <RadioButton Name=""RadRight"" Grid.Column=""2"" Content=""Right"" Foreground=""#CCCCCC"" VerticalAlignment=""Center""/>
                    </Grid>
                    <TextBlock Text=""Dots show only when desktop is focused. Hover to preview, click a dot to switch directly."" FontSize=""12"" Foreground=""#9A9A9A"" Margin=""0,10,0,0"" TextWrapping=""Wrap""/>
                </StackPanel>
            </Border>

            <Border Grid.Row=""3"" Background=""#11FFFFFF"" CornerRadius=""8"" BorderThickness=""1"" BorderBrush=""#1AFFFFFF"" Padding=""16"" Margin=""0,16,0,0"">
                <StackPanel VerticalAlignment=""Top"">
                    <TextBlock Text=""System Behaviors"" FontSize=""12"" FontWeight=""SemiBold"" Foreground=""#CCCCCC"" Margin=""0,0,0,8""/>
                    <CheckBox Name=""ChkAutoStart"" Content=""Launch Qwic seamlessly in background at PC startup"" Style=""{StaticResource Win11ToggleSwitch}""/>
                    <TextBlock Text=""After saving, Qwic runs in the tray. Double-click the tray icon to reopen Settings."" FontSize=""12"" Foreground=""#9A9A9A"" Margin=""0,10,0,0"" TextWrapping=""Wrap""/>
                </StackPanel>
            </Border>

            <Border Grid.Row=""4"" Background=""#11FFFFFF"" CornerRadius=""8"" BorderThickness=""1"" BorderBrush=""#1AFFFFFF"" Padding=""16"" Margin=""0,16,0,0"">
                <StackPanel VerticalAlignment=""Top"">
                    <TextBlock Text=""Quick Controls"" FontSize=""12"" FontWeight=""SemiBold"" Foreground=""#CCCCCC"" Margin=""0,0,0,8""/>
                    <TextBlock Text=""Desktop hotkeys: Press Space + Left Arrow for previous wallpaper, Space + Right Arrow for next wallpaper."" FontSize=""12"" Foreground=""#E6E6E6"" TextWrapping=""Wrap""/>
                    <TextBlock Text=""Tip: Open desktop first, then use the hotkeys."" FontSize=""12"" Foreground=""#9A9A9A"" Margin=""0,8,0,0"" TextWrapping=""Wrap""/>
                </StackPanel>
            </Border>

            <Grid Grid.Row=""5"" Margin=""0,24,0,0"">
                <Button Name=""BtnExit"" Content=""Quit App"" HorizontalAlignment=""Left"" Style=""{StaticResource Win11Button}"" Foreground=""#CCCCCC""/>
                <Button Name=""BtnSave"" Content=""Save and Run in Background"" HorizontalAlignment=""Right"" Style=""{StaticResource Win11AccentButton}""/>
            </Grid>
        </Grid>
    </Grid>
</Window>";
            System.IO.MemoryStream stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(xaml));
            _window = (Window)XamlReader.Load(stream);
            
            var chrome = new System.Windows.Shell.WindowChrome {
                CaptionHeight = 32,
                CornerRadius = new CornerRadius(8),
                GlassFrameThickness = new Thickness(-1)
            };
            System.Windows.Shell.WindowChrome.SetWindowChrome(_window, chrome);

            _window.SourceInitialized += (s, e) => {
                IntPtr hwnd = new WindowInteropHelper(_window).Handle;
                int trueValue = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref trueValue, Marshal.SizeOf(typeof(int)));
                int micaValue = 2;
                DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref micaValue, Marshal.SizeOf(typeof(int)));
            };
            
            var btnBrowse = (Button)_window.FindName("BtnBrowse");
            var btnExit = (Button)_window.FindName("BtnExit");
            var btnSave = (Button)_window.FindName("BtnSave");
            var chkLockScreen = (CheckBox)_window.FindName("ChkLockScreen");
            var txtFolder = (TextBlock)_window.FindName("TxtFolder");
            
            var chkDots = (CheckBox)_window.FindName("ChkDots");
            var radLeft = (RadioButton)_window.FindName("RadLeft");
            var radRight = (RadioButton)_window.FindName("RadRight");
            
            var chkAutoStart = (CheckBox)_window.FindName("ChkAutoStart");

            if (!string.IsNullOrEmpty(Program.Settings.WallpaperFolder)) {
                txtFolder.Text = Program.Settings.WallpaperFolder;
            }
            chkLockScreen.IsChecked = Program.Settings.ChangeLockScreen;
            chkDots.IsChecked = Program.Settings.EnableDotsOverlay;
            chkAutoStart.IsChecked = Program.IsAutoStartEnabled();
            
            if (Program.Settings.DotsPosition == "Left") radLeft.IsChecked = true;
            else radRight.IsChecked = true;

            btnBrowse.Click += (s, e) => {
                var fbd = new System.Windows.Forms.FolderBrowserDialog();
                if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                    txtFolder.Text = fbd.SelectedPath;
                }
            };

            btnExit.Click += (s, e) => {
                Program.ExitApp();
            };

            btnSave.Click += (s, e) => {
                Program.Settings.WallpaperFolder = txtFolder.Text;
                Program.Settings.ChangeLockScreen = chkLockScreen.IsChecked.HasValue ? chkLockScreen.IsChecked.Value : false;
                
                Program.Settings.EnableDotsOverlay = chkDots.IsChecked.HasValue ? chkDots.IsChecked.Value : true;
                Program.Settings.DotsPosition = radLeft.IsChecked == true ? "Left" : "Right";
                Program.SaveSettings();

                Program.SetAutoStart(chkAutoStart.IsChecked.HasValue ? chkAutoStart.IsChecked.Value : false);

                Program.WallpaperMgr.ReloadImages(txtFolder.Text);
                Program.UpdateOverlay();

                _window.Close();
                Program.ShowNotification();
            };

            _window.Show();
        }
    }
}
