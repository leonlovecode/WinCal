using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WinCal.Core.Models;
using WinCal.ViewModels;

namespace WinCal.Views.Controls;

public partial class EventItem : UserControl
{
    public EventItem()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 事件数据
    /// </summary>
    public static readonly DependencyProperty EventDataProperty =
        DependencyProperty.Register(
            nameof(EventData), typeof(CalendarEvent), typeof(EventItem),
            new PropertyMetadata(null, OnEventDataChanged));

    public CalendarEvent? EventData
    {
        get => (CalendarEvent?)GetValue(EventDataProperty);
        set => SetValue(EventDataProperty, value);
    }

    private static void OnEventDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var item = (EventItem)d;
        if (e.NewValue is not CalendarEvent evt) return;

        // 标题后追加日期
        string datePart;
        var startDate = evt.StartTime.Date;
        var endDate = evt.IsAllDay ? evt.EndTime.Date.AddDays(-1) : evt.EndTime.Date;
        if (endDate < startDate) endDate = startDate;
        if (startDate != endDate)
        {
            if (startDate.Year != endDate.Year)
                datePart = $"{startDate.Year}/{startDate.Month}/{startDate.Day}-{endDate.Year}/{endDate.Month}/{endDate.Day}";
            else
                datePart = $"{startDate.Month}月{startDate.Day}日-{endDate.Month}月{endDate.Day}日";
        }
        else
        {
            datePart = $"{startDate.Month}月{startDate.Day}日";
        }
        item.TitleText.Text = $"{evt.Title}({datePart})";

        // 设置时间文本
        item.TimeText.Text = EventListViewModel.FormatEventSummary(evt);

        // 判断事件是否已结束
        var now = DateTime.Now;
        bool isPast = evt.IsAllDay
            ? evt.EndTime.Date <= DateTime.Today
            : evt.EndTime <= now;

        if (isPast)
        {
            item.TitleText.Foreground = Application.Current.TryFindResource("TextSecondaryBrush") as System.Windows.Media.Brush
                ?? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x76, 0x76, 0x76));
            item.TitleText.TextDecorations = TextDecorations.Strikethrough;
            item.TimeText.Foreground = Application.Current.TryFindResource("TextSecondaryBrush") as System.Windows.Media.Brush
                ?? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x76, 0x76, 0x76));
            item.TimeText.TextDecorations = TextDecorations.Strikethrough;
            item.Opacity = 0.5;
        }
        else
        {
            item.TitleText.Foreground = Application.Current.TryFindResource("TextPrimaryBrush") as System.Windows.Media.Brush
                ?? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x1A, 0x1A, 0x1A));
            item.TitleText.TextDecorations = null;
            item.TimeText.Foreground = Application.Current.TryFindResource("TextSecondaryBrush") as System.Windows.Media.Brush
                ?? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x76, 0x76, 0x76));
            item.TimeText.TextDecorations = null;
            item.Opacity = 1.0;
        }
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        HoverBorder.Background = Application.Current.TryFindResource("HoverBrush") as System.Windows.Media.Brush;
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        HoverBorder.Background = null;
    }
}
