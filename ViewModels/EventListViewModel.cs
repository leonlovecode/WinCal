using WinCal.Core.Models;

namespace WinCal.ViewModels;

/// <summary>
/// 事件格式化工具方法
/// </summary>
public static class EventListViewModel
{
    /// <summary>
    /// 格式化事件时间显示
    /// </summary>
    public static string FormatEventTime(CalendarEvent evt)
    {
        if (evt.IsAllDay)
            return "全天";

        var start = evt.StartTime;
        var end = evt.EndTime;

        if (start.Date == end.Date)
        {
            // 同一天：显示 "10:00 - 11:00"
            return $"{start:HH:mm} - {end:HH:mm}";
        }

        // 跨天
        return $"{start:M月d日 HH:mm} - {end:M月d日 HH:mm}";
    }

    /// <summary>
    /// 格式化事件在列表中的摘要文本
    /// </summary>
    public static string FormatEventSummary(CalendarEvent evt)
    {
        string time = evt.IsAllDay ? "全天" : evt.StartTime.ToString("HH:mm");
        return time;
    }
}
