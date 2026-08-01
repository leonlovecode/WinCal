# miniCal — Windows 任务栏日历

> 一款轻量、优雅的 Windows 11 任务栏日历工具，灵感来自 macOS 平台的 Itsycal。

## 功能特性

- 🗓️ **系统托盘日历** — 点击托盘图标弹出月历面板，失焦自动收起
- 📅 **农历显示** — 每个日期格子下方显示农历日期
- 📌 **事件展示** — 有事件的日期显示彩色圆点，面板下方列出近期日程
- 🔍 **事件详情** — 鼠标悬停事件项，左侧弹出详情（标题、时间、地点、描述）
- 📌 **窗口固定** — 图钉按钮固定窗口，防止失焦关闭
- 🌐 **ICS 订阅** — 支持远程 .ics 日历订阅（Google Calendar、Outlook 等），支持多订阅聚合
- 🎨 **主题跟随** — 深色 / 浅色主题自动跟随系统
- 🔒 **单实例运行** — 防止重复启动

订阅日历可以参考：<https://yangh9.github.io/ChinaCalendar/>

## 技术栈

| 技术 | 说明 |
| ---- | ---- |
| C# 12 + .NET 8 | 主开发语言和运行时 |
| WPF | UI 框架，矢量渲染 + 自定义控件 |
| Hardcodet.NotifyIcon.Wpf | 系统托盘图标 |
| Ical.Net | ICS 日历文件解析 |

## 构建与运行

### 前置要求

- .NET 8 SDK + .NET 8 Desktop Runtime
- Windows 10 1903+ 或 Windows 11

### 开发调试

```bat
build.bat
```

### 发布

```bat
publish.bat
```

产物：`dist/WinCal.exe`（单文件，约 2-5 MB，需目标机器安装 .NET 8 Desktop Runtime）

## 配置

设置文件位于 `%LOCALAPPDATA%\miniCal\settings.json`，支持：

- 界面主题（深色 / 浅色 / 跟随系统）
- 字体大小（5 档）
- 开机自启动
- 日历数据源（ICS 订阅链接）
- 周起始日（周日 / 周一）
- 近期事件天数（1 / 3 / 7 天）
- ICS 刷新频率（10 / 30 / 60 / 120 分钟）

## License

MIT

## Credits

本项目基于 [ha0719/WinCal](https://github.com/ha0719/WinCal) (MIT License) 重构与优化。
