using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Toolbox
{
    /// <summary>
    /// 工具窗口用的图标加载工具：从嵌入资源 Icons/White|Black 加载 PNG，
    /// 自动根据 isDark 选对应套。失败时静默忽略（避免破坏工具本身功能）。
    /// </summary>
    public static class ThemeIconHelper
    {
        public static void SetIcon(Image img, string fileName, bool isDark)
        {
            if (img == null || string.IsNullOrEmpty(fileName)) return;
            string set = isDark ? "White" : "Black";
            try
            {
                var uri = new Uri(string.Format(
                    "pack://application:,,,/Toolbox;component/Icons/{0}/{1}", set, fileName),
                    UriKind.Absolute);
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = uri;
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                img.Source = bmp;
            }
            catch { /* 图标缺失不影响工具主流程 */ }
        }

        /// <summary>
        /// 把 IconPack 内的单色 SVG（如 "9-媒体/平板.svg"）渲染成 ImageSource，
        /// 用 brush 染色（默认白色），用于工具窗口顶部横幅图标。解析失败时静默忽略。
        /// </summary>
        public static void SetIconPackSvg(Image img, string iconPackRel, Brush brush = null)
        {
            if (img == null || string.IsNullOrEmpty(iconPackRel)) return;
            try
            {
                string rel = ResolveIconPackRel(iconPackRel);
                if (rel == null) return;
                var geo = SvgGeometryLoader.LoadGeometry(rel);
                if (geo == null) return;
                var drawing = new GeometryDrawing(brush ?? Brushes.White, null, geo);
                img.Source = new DrawingImage(drawing);
            }
            catch { /* 图标缺失不影响工具主流程 */ }
        }

        private static string ResolveIconPackRel(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            string tryRel = name.Trim();
            if (!tryRel.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            {
                if (tryRel.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    tryRel = tryRel.Substring(0, tryRel.Length - 4) + ".svg";
                else
                    tryRel = tryRel + ".svg";
            }
            if (IconPackManifest.AllFiles != null)
            {
                foreach (var rel in IconPackManifest.AllFiles)
                    if (string.Equals(rel, tryRel, StringComparison.OrdinalIgnoreCase)) return rel;
                string file = Path.GetFileName(tryRel);
                foreach (var rel in IconPackManifest.AllFiles)
                    if (rel.EndsWith("/" + file, StringComparison.OrdinalIgnoreCase)) return rel;
            }
            return null;
        }
    }
}
