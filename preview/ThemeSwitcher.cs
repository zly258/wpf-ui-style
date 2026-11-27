using System;
using System.IO;
using System.Windows;
using System.Windows.Markup;

namespace WpfStylePreview
{
    /// <summary>
    /// 运行时深浅主题切换。
    /// 主题控件以 StaticResource 解析 Brush.*，画刷在字典加载时会被冻结，
    /// 无法就地改色；因此切换时按同一套 Theme/*.xaml 重建资源树：
    /// 深色只把各控件字典内部的 Tokens.xaml 换成 Tokens.Dark.xaml，
    /// 不改任何控件模板，最后由主壳重建窗口让 StaticResource 重新解析。
    /// </summary>
    internal static class ThemeSwitcher
    {
        public static bool IsDark { get; private set; }

        public static void Apply(bool dark)
        {
            Application app = Application.Current;
            if (app == null) return;

            string themeDir = Path.Combine(AppContext.BaseDirectory, "Theme");
            string profile = app.TryFindResource("Density.Profile") as string;
            if (string.IsNullOrWhiteSpace(profile)) profile = "Medium";

            if (dark)
            {
                themeDir = PrepareDarkTheme(themeDir);
            }

            var root = new ResourceDictionary();
            root.MergedDictionaries.Add(Load(themeDir, "Theme.xaml"));
            root.MergedDictionaries.Add(LoadDensity(profile));

            app.Resources.MergedDictionaries.Clear();
            app.Resources.MergedDictionaries.Add(root);

            IsDark = dark;
        }

        private static ResourceDictionary LoadDensity(string profile)
        {
            return new ResourceDictionary
            {
                Source = new Uri(
                    "pack://application:,,,/WpfStylePreview;component/Theme/Density." +
                    profile + ".xaml",
                    UriKind.Absolute)
            };
        }

        /// <summary>
        /// 复制整套主题到临时目录，并把 Tokens.xaml 换成深色版本。
        /// 这样 Controls / Icons / Extras 之间原有的相对 Source 全部落在
        /// 深色树内，不需要改任何控件字典或业务 XAML。
        /// </summary>
        private static string PrepareDarkTheme(string themeDir)
        {
            string darkDir = Path.Combine(Path.GetTempPath(), "WpfStylePreview.ThemeDark");
            Directory.CreateDirectory(darkDir);

            foreach (string file in Directory.GetFiles(themeDir, "*.xaml"))
            {
                File.Copy(file, Path.Combine(darkDir, Path.GetFileName(file)), true);
            }

            File.Copy(
                Path.Combine(themeDir, "Tokens.Dark.xaml"),
                Path.Combine(darkDir, "Tokens.xaml"),
                true);

            return darkDir;
        }

        private static ResourceDictionary Load(string themeDir, string file)
        {
            string path = Path.Combine(themeDir, file);
            string text = File.ReadAllText(path);

            var context = new ParserContext
            {
                BaseUri = new Uri(themeDir + Path.DirectorySeparatorChar, UriKind.Absolute)
            };

            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(text)))
            {
                return (ResourceDictionary)XamlReader.Load(stream, context);
            }
        }
    }
}
