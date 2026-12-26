# 纳米工具箱 (Nano Toolbox)

一个基于 WPF / .NET Framework 4.8 的轻量 Windows 桌面工具合集，由 CMminecraft2014 利用业余时间独立开发，开箱即用、无需安装。

## 功能

**文件与文本**
- 批量重命名、文件哈希校验、文本编辑器 / 记事本、文本转换

**编码与生成**
- Base64 编解码、二维码生成、颜色拾取 / 取色器

**网络工具**
- IP 信息查询、Ping 测试、下载器

**系统工具**
- 进程管理器、性能监视器、计算器、单位换算

**屏幕与显示**
- 屏幕截图、屏幕坏点测试、磁盘填充测试、触摸点数测试、触摸屏测试

**自定义**
- 18 套内置主题（明 / 暗 × 9 种配色），支持自定义主题包（zip）
- 内置图标包，可为工具 / 分类自定义图标

## 技术栈

- .NET Framework 4.8
- WPF (XAML) + C#
- 动态主题资源 + 图标包清单

## 运行 / 编译

1. 安装 [.NET Framework 4.8 开发者包 / Visual Studio](https://dotnet.microsoft.com/)（勾选“.NET 桌面开发”工作负载）。
2. 用 Visual Studio 打开 `Toolbox.csproj` 并生成（Debug / Release 均可）。
3. 运行生成的 `Toolbox.exe`。

> 仓库提供 `.csproj` 工程文件；如需 `.sln` 解决方案，可在 Visual Studio 中新建解决方案并添加现有项目。

## 目录结构

```
IconPack/       内置图标资源（按类别分目录，SVG）
Icons/          界面图标（PNG）
Themes/         18 套 XAML 主题
*.xaml          各功能窗口 / 页面界面
*.xaml.cs       对应后台逻辑
Toolbox.csproj  工程文件
app.manifest    应用清单
```

## 许可

本项目采用 [MIT License](LICENSE)，可自由使用、修改、分发与商用，只需保留版权声明与许可文本。
