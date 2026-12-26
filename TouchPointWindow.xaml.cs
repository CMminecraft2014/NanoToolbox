using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Toolbox
{
    public partial class TouchPointWindow : UserControl, IThemeAware
    {
        private readonly Dictionary<int, Border> _markers = new Dictionary<int, Border>();
        private int _seq = 0;       // 累计点数（顺序编号）
        private int _max = 0;       // 最大同时触点
        private bool _mouseDown = false;

        public TouchPointWindow()
        {
            InitializeComponent();
            RefreshTheme(ThemeManager.IsDark);
        }

        public void RefreshTheme(bool isDark)
        {
            try { ThemeIconHelper.SetIconPackSvg(HeaderIcon, "8-界面/圆圈.svg", Brushes.White); }
            catch { }
        }

        // ---- 触摸事件 ----
        private void PointCanvas_TouchDown(object sender, TouchEventArgs e)
        {
            e.Handled = true;
            AddMarker(e.TouchDevice.Id, e.GetTouchPoint(PointCanvas).Position);
            PointCanvas.CaptureTouch(e.TouchDevice);
        }

        private void PointCanvas_TouchMove(object sender, TouchEventArgs e)
        {
            e.Handled = true;
            MoveMarker(e.TouchDevice.Id, e.GetTouchPoint(PointCanvas).Position);
        }

        private void PointCanvas_TouchUp(object sender, TouchEventArgs e)
        {
            e.Handled = true;
            RemoveMarker(e.TouchDevice.Id);
        }

        // ---- 鼠标事件（真实鼠标，单点）----
        private void PointCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.StylusDevice != null) return;
            _mouseDown = true;
            AddMarker(-1, e.GetPosition(PointCanvas));
        }

        private void PointCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.StylusDevice != null) return;
            if (_mouseDown) MoveMarker(-1, e.GetPosition(PointCanvas));
        }

        private void PointCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.StylusDevice != null) return;
            _mouseDown = false;
            RemoveMarker(-1);
        }

        private void AddMarker(int id, Point p)
        {
            _seq++;
            int number = _seq;
            var marker = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(17),
                Background = (Brush)FindResource("AccentPurpleBrush"),
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(2),
                Child = new TextBlock
                {
                    Text = number.ToString(),
                    Foreground = Brushes.White,
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            PointCanvas.Children.Add(marker);
            _markers[id] = marker;
            MoveMarker(id, p);
            _max = Math.Max(_max, _markers.Count);
            UpdateStats();
        }

        private void MoveMarker(int id, Point p)
        {
            if (_markers.TryGetValue(id, out var marker))
            {
                Canvas.SetLeft(marker, p.X - 17);
                Canvas.SetTop(marker, p.Y - 17);
            }
        }

        private void RemoveMarker(int id)
        {
            if (_markers.TryGetValue(id, out var marker))
            {
                PointCanvas.Children.Remove(marker);
                _markers.Remove(id);
                UpdateStats();
            }
        }

        private void UpdateStats()
        {
            StatCurrent.Text = $"当前触点：{_markers.Count}";
            StatMax.Text = $"最大同时：{_max}";
            StatTotal.Text = $"累计点数：{_seq}";
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            PointCanvas.Children.Clear();
            _markers.Clear();
            _seq = 0;
            _max = 0;
            _mouseDown = false;
            UpdateStats();
        }
    }
}
