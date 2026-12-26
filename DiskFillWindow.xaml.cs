using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Toolbox
{
    public partial class DiskFillWindow : UserControl, IThemeAware
    {
        private CancellationTokenSource _cts;
        private bool _running = false;

        public DiskFillWindow()
        {
            InitializeComponent();
            RefreshTheme(ThemeManager.IsDark);
            PopulateDrives();
        }

        public void RefreshTheme(bool isDark)
        {
            try { ThemeIconHelper.SetIconPackSvg(HeaderIcon, "9-媒体/储存卡.svg", Brushes.White); }
            catch { }
        }

        private void PopulateDrives()
        {
            try
            {
                DriveCombo.Items.Clear();
                foreach (var d in DriveInfo.GetDrives())
                {
                    if (!d.IsReady) continue;
                    if (d.DriveType != DriveType.Fixed && d.DriveType != DriveType.Removable) continue;
                    double freeGb = d.AvailableFreeSpace / 1024.0 / 1024.0 / 1024.0;
                    DriveCombo.Items.Add(new ComboBoxItem
                    {
                        Content = $"{d.Name.TrimEnd('\\')}  [{d.DriveType}]  剩余 {freeGb:F1} GB",
                        Tag = d.RootDirectory.FullName
                    });
                }
                if (DriveCombo.Items.Count > 0) DriveCombo.SelectedIndex = 0;
                else StatusText.Text = "未找到可用磁盘。";
            }
            catch (Exception ex) { StatusText.Text = "读取磁盘失败：" + ex.Message; }
        }

        private string SelectedRoot()
        {
            if (DriveCombo.SelectedItem is ComboBoxItem item && item.Tag is string root) return root;
            return null;
        }

        private async void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_running) return;
            string root = SelectedRoot();
            if (root == null) { SetStatus("请先选择目标磁盘。", false); return; }
            if (!long.TryParse(SizeBox.Text, out long mb) || mb <= 0) { SetStatus("单文件大小需为大于 0 的整数(MB)。", false); return; }
            if (!int.TryParse(CountBox.Text, out int count) || count <= 0) { SetStatus("文件数量需为大于 0 的整数。", false); return; }

            string folder = Path.Combine(root, "DiskFillTest");
            try { Directory.CreateDirectory(folder); }
            catch (Exception ex) { SetStatus("无法创建测试目录：" + ex.Message, false); return; }

            _running = true;
            BtnStart.IsEnabled = false;
            BtnStop.IsEnabled = true;
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            long sizeBytes = mb * 1024 * 1024;
            int done = 0;

            try
            {
                for (int i = 0; i < count; i++)
                {
                    token.ThrowIfCancellationRequested();
                    var di = new DriveInfo(root);
                    if (di.AvailableFreeSpace < sizeBytes + 4L * 1024 * 1024)
                    {
                        SetStatus($"磁盘剩余空间不足，已写入 {done} 个文件后停止。", false);
                        break;
                    }
                    string file = Path.Combine(folder, $"fill_{i + 1:D4}.bin");
                    await Task.Run(() => WriteFile(file, sizeBytes, token), token);
                    done++;
                    int pct = (int)((double)(i + 1) / count * 100);
                    Dispatcher.Invoke(() =>
                    {
                        FillProgress.Value = pct;
                        StatusText.Text = $"正在写入… 已完成 {done}/{count} 个文件（{mb * done} MB）。";
                    });
                }
                if (!token.IsCancellationRequested)
                    SetStatus($"完成：共写入 {done} 个文件，位于 {folder}。记得用完点「清理」。", true);
            }
            catch (OperationCanceledException)
            {
                SetStatus($"已停止，共写入 {done} 个文件。", false);
            }
            catch (Exception ex)
            {
                SetStatus("填充出错：" + ex.Message, false);
            }
            finally
            {
                _running = false;
                BtnStart.IsEnabled = true;
                BtnStop.IsEnabled = false;
            }
        }

        private static void WriteFile(string path, long sizeBytes, CancellationToken token)
        {
            byte[] buf = new byte[1 << 20]; // 1 MB 缓冲
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20))
            {
                long remaining = sizeBytes;
                while (remaining > 0 && !token.IsCancellationRequested)
                {
                    int chunk = (int)Math.Min(buf.Length, remaining);
                    fs.Write(buf, 0, chunk);
                    remaining -= chunk;
                }
                fs.Flush();
            }
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
            string root = SelectedRoot();
            if (root == null) return;
            string folder = Path.Combine(root, "DiskFillTest");
            try
            {
                if (Directory.Exists(folder))
                {
                    int n = Directory.GetFiles(folder).Length;
                    Directory.Delete(folder, true);
                    FillProgress.Value = 0;
                    SetStatus($"已清理 {n} 个测试文件。", true);
                }
                else
                {
                    SetStatus("没有需要清理的测试文件。", true);
                }
            }
            catch (Exception ex)
            {
                SetStatus("清理失败：" + ex.Message, false);
            }
        }

        private void SetStatus(string text, bool ok)
        {
            Dispatcher.Invoke(() => { StatusText.Text = text; });
        }
    }
}
