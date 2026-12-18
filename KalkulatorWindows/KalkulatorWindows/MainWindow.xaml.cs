using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace KalkulatorWindows
{
    public partial class MainWindow : Window
    {
        bool isDarkMode = true, isPolish = true;
        bool soundEnabled = true, historyOpen;

        readonly Calculator calculator = new();

        readonly ObservableCollection<HistoryItem> history = new();
        const int MaxHistory = 50;

        readonly Dictionary<string, Border> keyBorders = new();
        Border? pressedKey;

        readonly SoundPlayer[] sounds;

        const int Backdrop = 38, DarkMode = 20;

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("dwmapi.dll")]
        static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS margins);

        [StructLayout(LayoutKind.Sequential)]
        struct MARGINS
        {
            public int left, right, top, bottom;
        }

        public MainWindow()
        {
            InitializeComponent();
            TextInput += Window_TextInput;
            KeyDown += Window_KeyDown;
            SourceInitialized += Window_Initialized;

            sounds = new[]
            {
                CreateSound(760, 45, 0.30),
                CreateSound(520, 55, 0.30),
                CreateSound(980, 90, 0.34),
                CreateSound(420, 60, 0.30)
            };

            foreach (var child in KeysGrid.Children)
                if (child is Border { Child: TextBlock tb } border)
                    keyBorders[tb.Text] = border;

            HistoryList.ItemsSource = history;
            history.CollectionChanged += (_, _) =>
                HistoryEmptyText.Visibility = history.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            calculator.Calculated += (expression, result) =>
            {
                history.Insert(0, new HistoryItem(expression, result));
                while (history.Count > MaxHistory)
                    history.RemoveAt(history.Count - 1);
            };

            ApplyTheme();
            ApplyLanguage();
            UpdateDisplay();
        }

        void Window_Initialized(object sender, EventArgs e)
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            int backdrop = 3;

            DwmSetWindowAttribute(hwnd, Backdrop, ref backdrop, 4);

            MARGINS m = new MARGINS { left = -1, right = -1, top = -1, bottom = -1 };
            DwmExtendFrameIntoClientArea(hwnd, ref m);

            ApplyDarkMode();
        }

        void ApplyTheme()
        {
            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(
                new ResourceDictionary
                {
                    Source = new Uri("Themes/" +
                        (isDarkMode ? "DarkTheme.xaml" : "LightTheme.xaml"),
                        UriKind.Relative)
                });

            ThemeButtonText.Text = isDarkMode ? "☼" : "☾";
            ApplyDarkMode();
        }

        void ApplyDarkMode()
        {
            int value = isDarkMode ? 1 : 0;
            IntPtr hwnd = new WindowInteropHelper(this).Handle;

            if (hwnd != IntPtr.Zero)
                DwmSetWindowAttribute(hwnd, DarkMode, ref value, 4);
        }

        void ApplyLanguage()
        {
            HelpButton.ToolTip = isPolish ? "Pomoc" : "Help";
            LanguageButtonText.Text = isPolish ? "PL" : "EN";
            AppTitle.Text = isPolish ? "KALKULATOR" : "CALCULATOR";

            LanguageButton.ToolTip = isPolish ? "Zmień język" : "Change language";
            ThemeButton.ToolTip = isPolish ? "Zmień motyw" : "Change theme";
            MinimizeButton.ToolTip = isPolish ? "Minimalizuj" : "Minimize";
            MaximizeButton.ToolTip = isPolish ? "Maksymalizuj" : "Maximize";
            CloseButton.ToolTip = isPolish ? "Zamknij" : "Close";

            HistoryButton.ToolTip = isPolish ? "Historia (Ctrl+H)" : "History (Ctrl+H)";
            SoundButton.ToolTip = soundEnabled
                ? (isPolish ? "Wyłącz dźwięki" : "Turn sounds off")
                : (isPolish ? "Włącz dźwięki" : "Turn sounds on");

            HistoryTitle.Text = isPolish ? "HISTORIA" : "HISTORY";
            HistoryEmptyText.Text = isPolish ? "Brak historii" : "No history yet";
            ClearHistoryText.Text = isPolish ? "Wyczyść" : "Clear";
        }

        static ScaleTransform GetScale(Border b)
        {
            if (b.RenderTransform is ScaleTransform s) return s;

            s = new ScaleTransform(1, 1);
            b.RenderTransformOrigin = new Point(0.5, 0.5);
            b.RenderTransform = s;
            return s;
        }

        static void ScaleTo(Border b, double target, int ms)
        {
            var scale = GetScale(b);
            var anim = new DoubleAnimation(target, TimeSpan.FromMilliseconds(ms))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }

        static void Pulse(Border b)
        {
            var scale = GetScale(b);
            var anim = new DoubleAnimation(0.9, TimeSpan.FromMilliseconds(70))
            {
                AutoReverse = true,
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }

        void PressKey(string key)
        {
            if (keyBorders.TryGetValue(key, out var border))
                Pulse(border);
        }

        void CalculatorKey_Hover(object sender, MouseEventArgs e)
        {
            if (sender is Border b) ScaleTo(b, 1.05, 120);
        }

        void CalculatorKey_Leave(object sender, MouseEventArgs e)
        {
            if (sender is Border b) ScaleTo(b, 1.0, 150);
        }

        void CalculatorKey_Down(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border b)
            {
                pressedKey = b;
                ScaleTo(b, 0.92, 60);
            }
        }

        void CalculatorKey_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border b) return;

            ScaleTo(b, b.IsMouseOver ? 1.05 : 1.0, 130);

            if (pressedKey != b) return;
            pressedKey = null;

            if (b.Child is TextBlock tb)
                ProcessKey(tb.Text, animateKey: false);
        }

        void Window_TextInput(object sender, TextCompositionEventArgs e)
        {
            string? key = e.Text switch
            {
                "-" => "−",
                "*" => "×",
                "/" => "÷",
                "," => ".",
                "0" or "1" or "2" or "3" or "4" or "5" or "6" or "7" or "8" or "9"
                    or "+" or "." or "%" or "=" => e.Text,
                _ => null
            };

            if (key != null) ProcessKey(key);
        }

        void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
            {
                switch (e.Key)
                {
                    case Key.C: CopyResult(); e.Handled = true; return;
                    case Key.V: PasteValue(); e.Handled = true; return;
                    case Key.H: SetHistoryOpen(!historyOpen); e.Handled = true; return;
                }
            }

            if (e.Key == Key.Escape && historyOpen)
            {
                SetHistoryOpen(false);
                e.Handled = true;
                return;
            }

            string? key = e.Key switch
            {
                Key.Enter => "=",
                Key.Back => "⌫",
                Key.Escape or Key.Delete => "AC",
                Key.F9 => "±",
                _ => null
            };

            if (key == null) return;

            ProcessKey(key);
            e.Handled = true;
        }

        void ProcessKey(string key, bool animateKey = true)
        {
            if (animateKey) PressKey(key);
            PlayKeySound(key);

            if (calculator.HasError) calculator.Clear();

            if (key.Length == 1 && char.IsDigit(key[0]))
                calculator.InputDigit(key);
            else
                switch (key)
                {
                    case ".": calculator.InputDecimalSeparator(); break;
                    case "±": calculator.ToggleSign(); break;
                    case "⌫": calculator.Backspace(); break;
                    case "AC": calculator.Clear(); break;
                    case "=": calculator.Calculate(); break;
                    case "%": calculator.Percent(); break;
                    default: calculator.InputOperator(key); break;
                }

            UpdateDisplay(animate: key is "=" or "%");
        }

        void CopyResult()
        {
            if (calculator.HasError) return;

            try
            {
                Clipboard.SetText(calculator.DisplayText);
                AnimateResult(subtle: true);
            }
            catch (Exception) { }
        }

        void PasteValue()
        {
            try
            {
                if (!Clipboard.ContainsText()) return;

                string text = Clipboard.GetText();
                if (calculator.HasError) calculator.Clear();

                if (calculator.TryPaste(text))
                {
                    PlayKeySound("0");
                    UpdateDisplay(animate: true);
                }
            }
            catch (Exception) { }
        }

        void UpdateDisplay(bool animate = false)
        {
            ResultText.Text = calculator.HasError ? (isPolish ? "Błąd" : "Error") : calculator.DisplayText;
            ExpressionText.Text = calculator.ExpressionText;
            PreviewLabel.Text = calculator.HasError ? "" : calculator.PreviewText;

            if (animate) AnimateResult();
        }

        void AnimateResult(bool subtle = false)
        {
            var duration = TimeSpan.FromMilliseconds(subtle ? 180 : 240);
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };

            ResultText.BeginAnimation(OpacityProperty,
                new DoubleAnimation(subtle ? 0.35 : 0, 1, duration) { EasingFunction = ease });

            if (!subtle)
                ResultShift.BeginAnimation(TranslateTransform.YProperty,
                    new DoubleAnimation(12, 0, duration) { EasingFunction = ease });
        }

        void SetHistoryOpen(bool open)
        {
            if (historyOpen == open) return;
            historyOpen = open;

            double width = Math.Max(HistoryHost.ActualWidth, 300);
            var duration = TimeSpan.FromMilliseconds(240);

            if (open)
            {
                HistoryPanel.Visibility = Visibility.Visible;
                HistoryShift.BeginAnimation(TranslateTransform.XProperty,
                    new DoubleAnimation(width, 0, duration)
                    { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                HistoryPanel.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, duration));
                KeysGrid.BeginAnimation(OpacityProperty, new DoubleAnimation(0, duration));
                KeysGrid.IsHitTestVisible = false;
            }
            else
            {
                var slide = new DoubleAnimation(width, duration)
                { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn } };
                slide.Completed += (_, _) =>
                {
                    if (!historyOpen) HistoryPanel.Visibility = Visibility.Collapsed;
                };

                HistoryShift.BeginAnimation(TranslateTransform.XProperty, slide);
                KeysGrid.BeginAnimation(OpacityProperty, new DoubleAnimation(1, duration));
                KeysGrid.IsHitTestVisible = true;
            }
        }

        void HistoryItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border { DataContext: HistoryItem item })
            {
                calculator.RestoreValue(item.Result);
                PlayKeySound("0");
                UpdateDisplay(animate: true);
                SetHistoryOpen(false);
            }
        }

        void PlayKeySound(string key)
        {
            if (!soundEnabled) return;

            int kind = key switch
            {
                "=" => 2,
                "+" or "−" or "×" or "÷" => 1,
                _ when key.Length == 1 && (char.IsDigit(key[0]) || key[0] == '.') => 0,
                _ => 3
            };

            try { sounds[kind].Play(); }
            catch (Exception) { }
        }

        static SoundPlayer CreateSound(double frequency, int milliseconds, double volume)
        {
            const int sampleRate = 22050;
            int samples = sampleRate * milliseconds / 1000;
            int dataLength = samples * 2;

            var stream = new MemoryStream();
            using (var w = new BinaryWriter(stream, Encoding.ASCII, leaveOpen: true))
            {
                w.Write(Encoding.ASCII.GetBytes("RIFF"));
                w.Write(36 + dataLength);
                w.Write(Encoding.ASCII.GetBytes("WAVE"));
                w.Write(Encoding.ASCII.GetBytes("fmt "));
                w.Write(16);
                w.Write((short)1);
                w.Write((short)1);
                w.Write(sampleRate);
                w.Write(sampleRate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(Encoding.ASCII.GetBytes("data"));
                w.Write(dataLength);

                for (int i = 0; i < samples; i++)
                {
                    double t = (double)i / sampleRate;
                    double attack = Math.Min(1.0, i / (sampleRate * 0.002));
                    double envelope = Math.Exp(-t * 90) * attack;
                    double sample = Math.Sin(2 * Math.PI * frequency * t) * envelope * volume;
                    w.Write((short)(sample * short.MaxValue));
                }
            }

            stream.Position = 0;
            var player = new SoundPlayer(stream);

            try { player.Load(); }
            catch (Exception) { }

            return player;
        }

        void HeaderButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        void HeaderButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;

            if (sender == ThemeButton)
            {
                isDarkMode = !isDarkMode;
                ApplyTheme();
            }
            else if (sender == HelpButton)
                OpenHelp();
            else if (sender == HistoryButton)
                SetHistoryOpen(!historyOpen);
            else if (sender == ClearHistoryButton)
                history.Clear();
            else if (sender == SoundButton)
            {
                soundEnabled = !soundEnabled;
                SoundButtonText.Text = soundEnabled ? "🔊" : "🔇";
                ApplyLanguage();
            }
            else if (sender == LanguageButton)
            {
                isPolish = !isPolish;
                ApplyLanguage();
                UpdateDisplay();
            }
            else if (sender == MinimizeButton)
                WindowState = WindowState.Minimized;
            else if (sender == MaximizeButton)
                ToggleMaximize();
            else if (sender == CloseButton)
                Close();
        }

        void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource == sender)
            {
                if (e.ClickCount == 2) ToggleMaximize();
                else DragMove();
            }
        }

        void ToggleMaximize()
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal : WindowState.Maximized;

            MaximizeButtonText.Text = WindowState == WindowState.Maximized ? "❐" : "□";
        }

        void OpenHelp()
        {
            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "Pomoc.txt");

            if (System.IO.File.Exists(path))
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            else
                MessageBox.Show(isPolish ? "Nie znaleziono pliku Pomoc.txt" : "Pomoc.txt not found");
        }
    }
}