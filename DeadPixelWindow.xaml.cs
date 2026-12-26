using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Toolbox
{
    public partial class DeadPixelWindow : UserControl, IThemeAware
    {
        // 死点测试用到的纯色集合
        private static readonly (string Name, Brush Brush)[] Colors = new (string, Brush)[]
        {
            ("白", Brushes.White),
            ("黑", Brushes.Black),
            ("红", Brushes.Red),
            ("绿", Brushes.Lime),
            ("蓝", Brushes.Blue),
            ("青", Brushes.Cyan),
            ("品红", Brushes.Magenta),
            ("黄", Brushes.Yellow),
        };

        private int _index = 0;
        private readonly DispatcherTimer _cycleTimer;
        private Window _fsWin;

        public DeadPixelWindow()
        {
            InitializeComponent();
            RefreshTheme(ThemeManager.IsDark);
            _cycleTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _cycleTimer.Tick += (s, e) => CycleColor();
        }

        public void RefreshTheme(bool isDark)
        {
            try { ThemeIconHelper.SetIconPackSvg(HeaderIcon, "9-媒体/平板.svg", Brushes.White); }
            catch { }
        }

        private void ApplyColor(int index)
        {
            _index = (index % Colors.Length + Colors.Length) % Colors.Length;
            var (name, brush) = Colors[_index];
            ColorArea.Background = brush;
            ColorLabel.Text = "当前颜色：" + name;
            // 根据亮度切换提示文字颜色，保证可读
            ColorLabel.Foreground = (brush == Brushes.Black || brush == Brushes.Blue || brush == Brushes.Red)
                ? Brushes.LightGray : new SolidColorBrush(Color.FromRgb(0x55, 0x55, 0x55));
            if (_fsWin != null) _fsWin.Background = brush;
        }

        private void CycleColor()
        {
            ApplyColor(_index + 1);
        }

        private void BtnWhite_Click(object s, RoutedEventArgs e) => ApplyColor(0);
        private void BtnBlack_Click(object s, RoutedEventArgs e) => ApplyColor(1);
        private void BtnRed_Click(object s, RoutedEventArgs e) => ApplyColor(2);
        private void BtnGreen_Click(object s, RoutedEventArgs e) => ApplyColor(3);
        private void BtnBlue_Click(object s, RoutedEventArgs e) => ApplyColor(4);
        private void BtnCyan_Click(object s, RoutedEventArgs e) => ApplyColor(5);
        private void BtnMagenta_Click(object s, RoutedEventArgs e) => ApplyColor(6);
        private void BtnYellow_Click(object s, RoutedEventArgs e) => ApplyColor(7);

        private void BtnCycle_Click(object s, RoutedEventArgs e)
        {
            if (_cycleTimer.IsEnabled)
            {
                _cycleTimer.Stop();
                BtnCycle.Content = "自动轮播";
            }
            else
            {
                _cycleTimer.Start();
                BtnCycle.Content = "停止轮播";
            }
        }

        // 全屏模式：用无边框置顶窗口铺满整屏，点击 / 方向键 / 空格切换颜色，Esc 退出
        private void BtnFullScreen_Click(object s, RoutedEventArgs e)
        {
            if (_fsWin != null) return;
            var win = new Window
            {
                WindowStyle = WindowStyle.None,
                WindowState = WindowState.Maximized,
                Topmost = true,
                Background = Colors[_index].Brush,
                ShowInTaskbar = false,
                Cursor = Cursors.None
            };
            var tip = new TextBlock
            {
                Text = "点击 / 方向键 / 空格 切换颜色 · Esc 退出全屏",
                Foreground = new SolidColorBrush(Color.FromRgb(0x99, 0x99, 0x99)),
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 18, 14)
            };
            var grid = new Grid();
            grid.Children.Add(tip);
            win.Content = grid;
            win.PreviewMouseDown += (_, __) => CycleColor();
            win.PreviewKeyDown += (_, ke) =>
            {
                if (ke.Key == Key.Escape) CloseFullScreen();
                else CycleColor();
            };
            win.Closed += (_, __) => { _fsWin = null; BtnExitFs.IsEnabled = false; };
            _fsWin = win;
            BtnExitFs.IsEnabled = true;
            win.Show();
        }

        private void BtnExitFs_Click(object s, RoutedEventArgs e) => CloseFullScreen();

        private void CloseFullScreen()
        {
            try { _fsWin?.Close(); } catch { }
            _fsWin = null;
            BtnExitFs.IsEnabled = false;
        }
    }
}
