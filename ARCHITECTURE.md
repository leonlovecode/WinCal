# miniCal 架构文档

## 项目结构

```text
WinCal-main/
├── App.xaml / App.xaml.cs          # 应用入口，托盘图标，单实例保护
├── WinCal.csproj                   # 项目配置
│
├── Core/                           # 核心层
│   ├── Models/                     #   数据模型
│   │   ├── CalendarEvent.cs        #     事件（标题、时间、地点、描述）
│   │   └── CalendarDay.cs          #     日期格子（日期、农历、事件列表）
│   ├── Services/                   #   日历服务
│   │   ├── ICalendarService.cs     #     接口
│   │   ├── IcsCalendarService.cs   #     ICS 远程订阅（含磁盘缓存）
│   │   ├── AggregateCalendarService.cs  # 多数据源聚合
│   │   ├── EmptyCalendarService.cs #     空数据源（系统日历不可用时）
│   │   └── AppSettings.cs          #     设置持久化（JSON）
│   └── Helpers/                    #   工具类
│       ├── LunarCalendarHelper.cs  #     农历计算
│       ├── StartupHelper.cs        #     开机自启（注册表）
│       ├── ThemeHelper.cs          #     主题切换
│       ├── TrayIconGenerator.cs    #     托盘图标生成（多分辨率 ICO）
│       └── WindowPositionHelper.cs #     窗口定位（贴近任务栏）
│
├── ViewModels/                     # ViewModel 层
│   ├── CalendarViewModel.cs        #   日历主逻辑（月份导航、事件加载）
│   └── EventListViewModel.cs       #   事件格式化工具（静态方法）
│
├── Views/                          # 视图层
│   ├── PopupWindow.xaml / .cs      #   弹出日历主窗口
│   ├── SettingsWindow.xaml / .cs   #   设置窗口
│   ├── EventDetailWindow.xaml / .cs #  事件详情浮层
│   ├── Controls/                   #   自定义控件
│   │   ├── MonthCalendar.xaml / .cs #   月历控件
│   │   ├── DayCell.xaml / .cs      #   日期格子
│   │   └── EventItem.xaml / .cs    #   事件项
│   └── Themes/                     #   主题资源
│       ├── Light.xaml              #     浅色
│       └── Dark.xaml               #     深色
│
├── build.bat                       # 开发构建（暂停）
├── build_nopause.bat               # 开发构建（不暂停）
├── publish.bat                     # 一键发布
├── README.md                       # 项目说明
├── ARCHITECTURE.md                 # 架构文档
├── CHANGELOG.md                    # 更新日志
├── LICENSE                         # MIT 许可证
└── .gitignore                      # Git 忽略规则
```

## 数据流

```text
用户点击托盘图标
  → TogglePopup() 显示 PopupWindow
    → CalendarViewModel 加载事件
      → ICalendarService.GetEventsAsync()
        → IcsCalendarService: 内存缓存 → 磁盘缓存 → 网络下载
        → EmptyCalendarService: 返回空列表
      → GenerateCalendarGrid() 生成 42 个日期格子
      → GenerateUpcomingEvents() 生成近期事件列表
    → UI 渲染（MonthCalendar + EventList）
```

## 关键设计决策

### 为什么不用 Windows 日历 API

需要安装 Windows 10 SDK + CsWinRT，增加构建复杂度。当前通过 ICS 订阅满足需求。

### 为什么用 Hide/Show 而非 Close 复用窗口

WPF 窗口的 HwndSource（D3D 渲染资源）销毁是异步的，Close 后旧资源不会立即释放。Hide/Show 复用单例避免重复创建 HwndSource，内存更稳定。

### ICS 缓存策略

三层加载：内存缓存（毫秒）→ 磁盘缓存（毫秒）→ 网络下载（秒级）。磁盘缓存位于 `%LOCALAPPDATA%\WinCal\cache\{url_hash}.ics`。

### 单实例保护

使用 `Global\WinCal_miniCal_SingleInstance` 命名 Mutex，第二个实例检测到锁后直接退出。

### 跨天日期刷新

开机自启动后应用可能跨天仍显示前一天日期。`PopupWindow.RefreshOnShow()` 在每次显示前比较 `DateTime.Today` 与 `SelectedDate.Date`，跨天时调用 `NavigateToToday()` 重置。开销可忽略（仅一次日期比较，跨天仅一天一次）。

## 发布配置

Framework-dependent + SingleFile，产物约 2-5 MB，需目标机器安装 .NET 8 Desktop Runtime。
