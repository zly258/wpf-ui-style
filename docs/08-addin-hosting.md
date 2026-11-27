# 08 · CAD/BIM 插件宿主接入指南 (Class Library / 无 App.xaml 场景)

在 Inventor、AutoCAD、Plant 3D、Revit 等桌面软件插件中，WPF 界面通常运行在**类库（DLL）**内，没有独立的 `App.xaml`，且宿主进程本身可能已存在 `System.Windows.Application.Current`。本文档规范如何在不污染宿主的前提下安全加载 `wpf-ui-style` 主题。

## 1. 严禁污染 `Application.Current.Resources`

- **不要**把 `Theme.xaml` 直接 `Add` 到 `Application.Current.Resources.MergedDictionaries`：在 AutoCAD / Revit 宿主中，这会修改宿主或其他插件的全局隐式样式（`Button`、`TextBlock`、`ScrollBar` 等），引发难以排查的样式冲突。
- **正确做法**：将 `Theme.xaml` 合并到插件自身的 `Window.Resources` 或根 `UserControl.Resources` 中（采用 Pack URI）。

```xml
<Window x:Class="MyPlugin.UI.SettingsDialog"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="参数设置"
        Width="560"
        SizeToContent="Height"
        MinWidth="{StaticResource Layout.WindowMinWidth}"
        MinHeight="320"
        WindowStartupLocation="CenterOwner"
        Background="{StaticResource Brush.WindowBackground}">
    <Window.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <!-- 将 MyPlugin.UI 替换为包含 Theme/ 目录的实际程序集名 -->
                <ResourceDictionary Source="pack://application:,,,/MyPlugin.UI;component/Theme/Theme.xaml" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Window.Resources>
    <!-- 页面内容 -->
</Window>
```

> **提示**：若窗口内需要停靠在 CAD 侧边栏（DockablePane / PaletteSet，宽度通常 < 520 DIP），建议直接加载 `Theme.Compact.xaml` 并按 R17 使用 `FormStack` 单列排布。

## 2. 绑定宿主主窗口句柄（Owner）

在弹出模态或非模态窗口前，必须显式绑定宿主主窗口作为 `Owner`，否则窗口容易被宿主遮挡或切到后台导致交互假死：

```csharp
using System;
using System.Windows;
using System.Windows.Interop;

public static class HostWindowHelper
{
    public static bool? ShowModalWithOwner(Window dialog, IntPtr hostMainWindowHandle)
    {
        if (hostMainWindowHandle != IntPtr.Zero)
        {
            new WindowInteropHelper(dialog).Owner = hostMainWindowHandle;
        }
        return dialog.ShowDialog();
    }
}
```

- **Inventor**：传入 `new IntPtr(inventorApp.MainFrameHWND)`
- **Revit**：传入 `uiApplication.MainWindowHandle`
- **AutoCAD / Plant 3D**：优先使用宿主托管接口 `Autodesk.AutoCAD.ApplicationServices.Application.ShowModalWindow(dialog)` / `ShowModelessWindow(dialog)`。

## 3. 多目标编译与资源打包注意事项

- 在 `.csproj` 中确保 `Theme/*.xaml` 以 `<Page>`（默认）编译进 BAML，这样 `pack://application:,,,/<Assembly>;component/Theme/Theme.xaml` 在 `net48` 与 `net8.0-windows` 下均可零外部文件依赖加载。
- 宿主程序普遍启用 Per-Monitor V2 DPI 感知，严格遵守 R9、R11、R17 的弹性布局与 `Layout.*` 令牌即可保证在 125% / 150% / 200% DPI 下无截断。

## 4. 与宿主 Ribbon 图标规范的分工

- **宿主 Ribbon 按钮**（位于 CAD 顶部工具栏，需适配亮/暗宿主皮肤）：遵循宿主插件规范（如 `autodesk-addin-development` 的 32×32 / 16×16 工程蓝底板白线图标）。
- **WPF 弹窗 / 停靠面板内部**：严格遵循本规范 R10（默认纯文本，不加装饰图标；工具条纯图标按钮使用 `Theme/Icons.xaml` 并绑定 `ToolTip`）。

## 5. 启用深色主题（`Theme/Tokens.Dark.xaml`）

针对 AutoCAD 等默认深色界面的宿主，包内已提供与 `Tokens.xaml` 100% 键名对齐的 `Theme/Tokens.Dark.xaml`（含前景、背景、强调、悬浮、按下、选中、禁用、徽章、焦点环、Tooltip 与滚动条全量 44 组色值，全部通过 `ContrastCheck.py` WCAG 校验）：

- **纯深色插件（推荐，零改控件模板）**：将工程副本中的 `Theme/Tokens.xaml` 直接替换为 `Theme/Tokens.Dark.xaml`（重命名为 `Tokens.xaml`），无需修改任何业务 XAML 或控件模板。
- **运行时深浅热切换**：由于内置 `Controls.xaml` / `DataControls.xaml` / `Extras.xaml` / `Icons.xaml` 默认以 `StaticResource` 解析 `Brush.*`（与契约测试保持一致），如需同一进程内实时切换浅色/深色，请先将控件字典中的 `{StaticResource Brush.*}` 批量改为 `{DynamicResource Brush.*}`，再按 `DensitySwitcher` 同理动态替换 `Tokens.xaml` / `Tokens.Dark.xaml`。
