# Changelog

## 2026-07-31

### 修复

- 修复开机自启动后跨天日期未刷新问题（显示前检查并重置到今日）
- 托盘提示文本星期显示改为中文（星期一至星期日）
- 设置页底部签名统一为小写

### 文档

- 新增 .gitignore（.NET / IDE / OS 忽略规则）
- 新增 LICENSE（MIT, Copyright）
- 文档全面对齐：README、ARCHITECTURE、CHANGELOG 与代码一致

## 2026-07-30

### 优化

- 代码清理：删除所有死代码（EventDetailPopup、MockCalendarService、CalendarAccountInfo、WindowsCalendarService）
- 删除未使用的 NuGet 包（CommunityToolkit.Mvvm）
- 删除未使用的主题资源（PressedBrush、SelectedBrush、ShadowColor、Overlay/AutoHide 滚动条样式）
- 删除未使用的设置项（ShowHeaderDateTime、TimeFormat）
- 删除未使用的接口方法（GetCalendarAccountsAsync、OpenSystemCalendarApp）
- 修复 lambda 委托无法正确取消订阅的问题
- 发布脚本改为英文提示，修复编码乱码

### 功能

- 单实例保护（Mutex），防止重复启动
- 发布模式改为 Framework-dependent（~2-5 MB）

## 2026-07-29

### UI 优化

- 事件详情窗口支持段落间距（按换行拆分段落）
- 中文文本使用 Microsoft YaHei UI 字体，两端对齐
- 滚动条样式优化（Fluent 风格，不覆盖内容）
- 托盘图标多分辨率生成（16/24/32/48/64/96）
- 窗口固定功能（图钉按钮）

## 2026-07-28

### 优化

- 移除系统日历拦截器（SystemCalendarInterceptor）
- 内存占用优化分析

## 2026-05-07

### 功能

- ICS 日历磁盘缓存（内存 → 磁盘 → 网络三层加载策略）
- ICS 农历节假日去重（同日同标题前缀只保留跨度最长版本）
- 日历格子多圆点支持（最多 3 个，按颜色去重）
- 全天事件日期倒挂修复

## 2026-05-05 ~ 05-06

### 功能

- 设置窗口（11 项设置）
- ICS 远程日历订阅
- 多数据源聚合
- 系统主题自动跟随
- 设置持久化

## 2026-05-04 及之前

### 功能

- MVP：系统托盘、月历视图、事件展示、事件详情、面板体验、主题
