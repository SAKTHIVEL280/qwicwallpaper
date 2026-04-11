using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Animation;

namespace Qwic {
    public class OverlayWindow : Window {
        [DllImport("user32.dll", SetLastError = true)]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetClassName(IntPtr hWnd, System.Text.StringBuilder lpClassName, int nMaxCount);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private StackPanel _dotsPanel;
        private Popup _previewPopup;
        private Image _previewImage;
        private int _maxDots = 10;
        
        private System.Windows.Threading.DispatcherTimer _focusTimer;
        private bool _isOverlayVisible = true;
        
        public OverlayWindow() {
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.Topmost = true;
            this.ShowInTaskbar = false;
            this.SizeToContent = SizeToContent.WidthAndHeight;
            this.Opacity = 0; 

            _dotsPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(20) };
            
            // Preview Image Container
            _previewImage = new Image { Width = 250, Stretch = Stretch.Uniform, Margin = new Thickness(0) };
            Border previewBorder = new Border {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#18181B")),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333")),
                Child = _previewImage,
                Padding = new Thickness(8),
                Margin = new Thickness(0,0,0,15),
                Opacity = 0 // Used for manual buttery fade
            };

            previewBorder.Effect = new System.Windows.Media.Effects.DropShadowEffect {
                Color = Colors.Black, BlurRadius = 15, ShadowDepth = 5, Opacity = 0.5
            };
            
            _previewPopup = new Popup {
                Child = previewBorder,
                Placement = PlacementMode.Top,
                AllowsTransparency = true,
                PopupAnimation = PopupAnimation.None, // WE DO NOT use standard OS fade because it forces a delay loop!
                IsHitTestVisible = false,
                VerticalOffset = -10
            };

            Grid mainGrid = new Grid();
            mainGrid.Children.Add(_dotsPanel);
            mainGrid.Children.Add(_previewPopup);

            this.Content = mainGrid;

            this.SourceInitialized += (s, e) => {
                IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
                int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
                SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);
                UpdatePosition();
            };

            Program.WallpaperMgr.IndexChanged += OnIndexChanged;
            Program.WallpaperMgr.ImagesLoaded += OnImagesLoaded;

            RefreshDots();

            _focusTimer = new System.Windows.Threading.DispatcherTimer();
            _focusTimer.Interval = TimeSpan.FromMilliseconds(100);
            _focusTimer.Tick += (s, e) => CheckVisibility();
            _focusTimer.Start();
        }

        private bool IsDesktopActive()
        {
            IntPtr fgWindow = GetForegroundWindow();
            if (fgWindow == IntPtr.Zero) return false;

            System.Text.StringBuilder className = new System.Text.StringBuilder(256);
            GetClassName(fgWindow, className, className.Capacity);
            string cls = className.ToString();

            return cls == "Progman" || cls == "WorkerW";
        }

        private void CheckVisibility() {
            bool shouldBeVisible = IsDesktopActive();
            if (shouldBeVisible != _isOverlayVisible) {
                _isOverlayVisible = shouldBeVisible;

                var anim = new DoubleAnimation {
                    To = shouldBeVisible ? 1.0 : 0.0,
                    Duration = TimeSpan.FromMilliseconds(250), // Snappier overall fade
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                this.IsHitTestVisible = shouldBeVisible;
                this.BeginAnimation(Window.OpacityProperty, anim);
            }
        }

        private void OnIndexChanged(int index, int total) {
            Dispatcher.Invoke(() => RefreshDots());
        }

        private void OnImagesLoaded(List<string> images) {
            Dispatcher.Invoke(() => RefreshDots());
        }

        public void UpdatePosition() {
            this.UpdateLayout();
            
            var workArea = SystemParameters.WorkArea;
            this.Top = workArea.Bottom - this.ActualHeight;

            if (Program.Settings.DotsPosition == "Left") {
                this.Left = workArea.Left + 20;
            } else {
                this.Left = workArea.Right - this.ActualWidth - 20;
            }
        }

        private void RefreshDots() {
            var images = Program.WallpaperMgr.Images;
            if (images == null || images.Count == 0) return;

            int total = images.Count;
            int current = Program.WallpaperMgr.CurrentIndex;
            
            int start = 0;
            int end = total - 1;

            if (total > _maxDots) {
                int safeCurrent = current < 0 ? 0 : current;
                start = safeCurrent - (_maxDots / 2);
                if (start < 0) start = 0;
                end = start + _maxDots - 1;
                
                if (end >= total) {
                    end = total - 1;
                    start = end - _maxDots + 1;
                }
            }

            // Determine if we can reuse the existing controls for a buttery transit
            bool needsRebuild = _dotsPanel.Children.Count != (end - start + 1);
            if (!needsRebuild) {
                for (int i = 0; i < (end - start + 1); i++) {
                    Border hitTarget = (Border)_dotsPanel.Children[i];
                    if ((int)hitTarget.Tag != (start + i)) { needsRebuild = true; break; }
                }
            }

            if (needsRebuild) {
                _dotsPanel.Children.Clear();
                for (int i = start; i <= end; i++) {
                    bool isSelected = (i == current);
                    int targetIndex = i;

                    SolidColorBrush fillBrush = new SolidColorBrush(isSelected ? Colors.White : (Color)ColorConverter.ConvertFromString("#888888"));

                    Border hitTarget = new Border {
                        Background = Brushes.Transparent, 
                        Width = 24, 
                        Height = 24,
                        Margin = new Thickness(2),
                        Cursor = Cursors.Hand,
                        Tag = targetIndex // Save index so we can recycle
                    };

                    Ellipse dot = new Ellipse {
                        Width = isSelected ? 12 : 8,
                        Height = isSelected ? 12 : 8,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Fill = fillBrush
                    };

                    var shadowEffect = new System.Windows.Media.Effects.DropShadowEffect {
                        Color = Colors.Black, BlurRadius = isSelected ? 12 : 4, ShadowDepth = 1, Opacity = 0.8
                    };
                    dot.Effect = shadowEffect;
                    hitTarget.Child = dot;

                    // Hover Mechanics
                    hitTarget.MouseEnter += (s, e) => {
                        fillBrush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation {
                            To = Colors.White, Duration = TimeSpan.FromMilliseconds(150),
                            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                        });
                        
                        shadowEffect.BeginAnimation(System.Windows.Media.Effects.DropShadowEffect.BlurRadiusProperty, new DoubleAnimation {
                            To = 12, Duration = TimeSpan.FromMilliseconds(150),
                            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                        });

                        dot.BeginAnimation(Ellipse.WidthProperty, new DoubleAnimation {
                            To = 12, Duration = TimeSpan.FromMilliseconds(150), EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                        });
                        dot.BeginAnimation(Ellipse.HeightProperty, new DoubleAnimation {
                            To = 12, Duration = TimeSpan.FromMilliseconds(150), EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                        });

                        ShowPreview(images[targetIndex], hitTarget);
                    };
                    
                    hitTarget.MouseLeave += (s, e) => {
                        if (Program.WallpaperMgr.CurrentIndex != targetIndex) {
                            fillBrush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation {
                                To = (Color)ColorConverter.ConvertFromString("#888888"), Duration = TimeSpan.FromMilliseconds(200),
                                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                            });
                            shadowEffect.BeginAnimation(System.Windows.Media.Effects.DropShadowEffect.BlurRadiusProperty, new DoubleAnimation {
                                To = 4, Duration = TimeSpan.FromMilliseconds(200),
                                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                            });
                            dot.BeginAnimation(Ellipse.WidthProperty, new DoubleAnimation {
                                To = 8, Duration = TimeSpan.FromMilliseconds(200), EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                            });
                            dot.BeginAnimation(Ellipse.HeightProperty, new DoubleAnimation {
                                To = 8, Duration = TimeSpan.FromMilliseconds(200), EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                            });
                        }
                        
                        // Rapidly fade popup out manually
                        var previewBorder = (Border)_previewPopup.Child;
                        previewBorder.BeginAnimation(Border.OpacityProperty, new DoubleAnimation {
                            To = 0.0, Duration = TimeSpan.FromMilliseconds(100), EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                        });
                        // Then formally close it asynchronously
                        System.Threading.Tasks.Task.Delay(100).ContinueWith(_ => Dispatcher.Invoke(() => { _previewPopup.IsOpen = false; }));
                    };

                    hitTarget.MouseLeftButtonDown += (s, e) => {
                        Program.WallpaperMgr.SetImageAbsolute(targetIndex);
                    };

                    _dotsPanel.Children.Add(hitTarget);
                }
            } else {
                // EXTREME BUTTER: Only Animate Active Variables if Layout Exists!
                for (int i = 0; i < _dotsPanel.Children.Count; i++) {
                    Border hitTarget = (Border)_dotsPanel.Children[i];
                    int targetIndex = (int)hitTarget.Tag;
                    bool isSelected = (targetIndex == current);

                    Ellipse dot = (Ellipse)hitTarget.Child;
                    SolidColorBrush fillBrush = (SolidColorBrush)dot.Fill;
                    var shadowEffect = (System.Windows.Media.Effects.DropShadowEffect)dot.Effect;

                    fillBrush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation {
                        To = isSelected ? Colors.White : (Color)ColorConverter.ConvertFromString("#888888"),
                        Duration = TimeSpan.FromMilliseconds(250),
                        EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                    });
                    
                    shadowEffect.BeginAnimation(System.Windows.Media.Effects.DropShadowEffect.BlurRadiusProperty, new DoubleAnimation {
                        To = isSelected ? 12 : 4,
                        Duration = TimeSpan.FromMilliseconds(250),
                        EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                    });

                    // Fun bouncy dynamic scaling for tracking wallpaper shifts
                    dot.BeginAnimation(Ellipse.WidthProperty, new DoubleAnimation {
                        To = isSelected ? 12 : 8, Duration = TimeSpan.FromMilliseconds(300), EasingFunction = new BackEase { Amplitude = 0.8, EasingMode = EasingMode.EaseOut }
                    });
                    dot.BeginAnimation(Ellipse.HeightProperty, new DoubleAnimation {
                        To = isSelected ? 12 : 8, Duration = TimeSpan.FromMilliseconds(300), EasingFunction = new BackEase { Amplitude = 0.8, EasingMode = EasingMode.EaseOut }
                    });
                }
            }
            
            UpdatePosition();
        }

        private void ShowPreview(string imagePath, UIElement target) {
            try {
                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(imagePath);
                bmp.DecodePixelWidth = 250;
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                
                var previewBorder = (Border)_previewPopup.Child;
                _previewImage.Source = bmp;
                _previewPopup.PlacementTarget = target;
                _previewPopup.IsOpen = true;

                // Execute ultra-fluid manual fade entrance
                previewBorder.BeginAnimation(Border.OpacityProperty, new DoubleAnimation {
                    From = 0.0, To = 1.0, Duration = TimeSpan.FromMilliseconds(150), EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                });

            } catch (Exception ex) {
                Program.LogError("OverlayPreview", ex);
            } 
        }

        protected override void OnClosed(EventArgs e) {
            _focusTimer.Stop();
            Program.WallpaperMgr.IndexChanged -= OnIndexChanged;
            Program.WallpaperMgr.ImagesLoaded -= OnImagesLoaded;
            base.OnClosed(e);
        }
    }
}
