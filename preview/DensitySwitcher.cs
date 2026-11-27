using System;
using System.Collections.Generic;
using System.Windows;

namespace WpfStylePreview
{
    /// <summary>
    /// 运行时密度切换。主题控件全部使用 {DynamicResource Layout.*}，
    /// 因此在应用级合并字典末尾替换 Density.*.xaml 即可整窗换挡。
    /// </summary>
    internal static class DensitySwitcher
    {
        public static void Apply(string profile)
        {
            if (string.IsNullOrWhiteSpace(profile)) return;

            if (string.Equals(profile, "Compact", StringComparison.OrdinalIgnoreCase)) profile = "Compact";
            else if (string.Equals(profile, "Relaxed", StringComparison.OrdinalIgnoreCase)) profile = "Relaxed";
            else profile = "Medium";

            Application app = Application.Current;
            if (app == null) return;

            var dictionary = new ResourceDictionary
            {
                Source = new Uri(
                    "pack://application:,,,/WpfStylePreview;component/Theme/Density." + profile + ".xaml",
                    UriKind.Absolute)
            };

            var visited = new HashSet<ResourceDictionary>();
            foreach (ResourceDictionary owner in Enumerate(app.Resources, visited))
            {
                var merged = owner.MergedDictionaries;
                for (int i = merged.Count - 1; i >= 0; i--)
                {
                    Uri source = merged[i].Source;
                    string name = source == null ? null : System.IO.Path.GetFileName(source.OriginalString);
                    if (name != null &&
                        name.StartsWith("Density.", StringComparison.OrdinalIgnoreCase))
                    {
                        merged[i] = dictionary;
                        return;
                    }
                }
            }

            app.Resources.MergedDictionaries.Add(dictionary);
        }

        private static IEnumerable<ResourceDictionary> Enumerate(
            ResourceDictionary root, HashSet<ResourceDictionary> visited)
        {
            if (root == null || !visited.Add(root)) yield break;

            yield return root;

            foreach (ResourceDictionary child in root.MergedDictionaries)
            {
                foreach (ResourceDictionary nested in Enumerate(child, visited))
                {
                    yield return nested;
                }
            }
        }
    }
}
