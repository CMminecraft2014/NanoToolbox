using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Toolbox
{
    public partial class TouchTestWindow : UserControl, IThemeAware
    {
        private static readonly Brush[] Palette = new[]
        {
            Brushes.Crimson, Brushes.ForestGreen, Brushes.RoyalBlue,
            Brushes.DarkOrange, Brushes.Purple, Brushes.Teal,
            Brushes.Magenta, Brushes.SaddleBrown
        };

        private readonly Dictionary<int, Polyline> _strokes = new Dictionary<int, Polyline>();
        private bool _mouseDown = false;

        public TouchTestWindow()
        {
            InitializeComponent();
            RefreshTheme(ThemeManager.IsDark);
        }

        public void RefreshTheme(bool isDark)
        {
            try { ThemeIconHelper.SetIconPackSvg(HeaderIcon, "9-媒体/手机.svg", Brushes.White); }
            catch { }
        }

        // ---- 触摸事件（多点触控，每个手指一个独立 TouchDevice.Id）----
        private void TouchCanvas_TouchDown(object sender, TouchEventArgs e)
        {
            e.Handled = true; // 标记为已处理，阻止框架把触摸提升为鼠标，避免重复绘制
            int id = e.TouchDevice.Id;
            var p = e.GetTouchPoint(TouchCanvas).Position;
            var poly = new Polyline
            {
                Stroke = Palette[Math.Abs(id) % Palette.Length],
                StrokeThickness = 5,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            poly.Points.Add(p);
            TouchCanvas.Children.Add(poly);
            _strokes[id] = poly;
            TouchCanvas.CaptureTouch(e.TouchDevice);
            UpdateHint();
        }

        private void TouchCanvas_TouchMove(object sender, TouchEventArgs e)
        {
            e.Handled = true;
            if (_strokes.TryGetValue(e.TouchDevice.Id, out var poly))
                poly.Points.Add(e.GetTouchPoint(TouchCanvas).Position);
        }

        private void TouchCanvas_TouchUp(object sender, TouchEventArgs e)
        {
            e.Handled = true;
            _strokes.Remove(e.TouchDevice.Id);
            UpdateHint();
        }

        // ---- 鼠标事件（仅真实鼠标；触摸会被上面 Handled 拦截，不会走到这里）----
        private void TouchCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.StylusDevice != null) return; // 触摸/笔产生的鼠标事件忽略
            _mouseDown = true;
            var p = e.GetPosition(TouchCanvas);
            var poly = new Polyline
            {
                Stroke = Palette[0],
                StrokeThickness = 5,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            poly.Points.Add(p);
            TouchCanvas.Children.Add(poly);
            _strokes[-1] = poly;
            UpdateHint();
        }

        private void TouchCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.StylusDevice != null) return;
            if (!_mouseDown || !_strokes.TryGetValue(-1, out var poly)) return;
            poly.Points.Add(e.GetPosition(TouchCanvas));
        }

        private void TouchCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.StylusDevice != null) return;
            _mouseDown = false;
            _strokes.Remove(-1);
            UpdateHint();
        }

        private void UpdateHint()
        {
            int count = _strokes.Count;
            HintText.Text = count > 0 ? $"当前触点：{count}" : "当前触点：0（在画板上涂抹试试）";
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TouchCanvas.Children.Clear();
            _strokes.Clear();
            _mouseDown = false;
            UpdateHint();
        }
    }
}
