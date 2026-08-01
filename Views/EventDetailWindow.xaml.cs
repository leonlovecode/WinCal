using System.Linq;
using System.Windows;
using WinCal.Core.Models;
using WinCal.ViewModels;

namespace WinCal.Views;

public partial class EventDetailWindow : Window
{
    public EventDetailWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 显示指定事件的详情，并定位到主面板左侧
    /// </summary>
    public void ShowEvent(CalendarEvent evt, Window mainPanel)
    {
        DetailTitle.Text = evt.Title;
        DetailTime.Text = EventListViewModel.FormatEventTime(evt);

        // 地点
        if (!string.IsNullOrEmpty(evt.Location))
        {
            LocationPanel.Visibility = Visibility.Visible;
            DetailLocation.Text = evt.Location;
        }
        else
        {
            LocationPanel.Visibility = Visibility.Collapsed;
        }

        // 日历来源
        if (!string.IsNullOrEmpty(evt.CalendarName))
        {
            CalendarPanel.Visibility = Visibility.Visible;
            DetailCalendar.Text = evt.CalendarName;
        }
        else
        {
            CalendarPanel.Visibility = Visibility.Collapsed;
        }

        // 描述（按换行拆分为段落，段落间加间距）
        if (!string.IsNullOrEmpty(evt.Description))
        {
            DescSeparator.Visibility = Visibility.Visible;
            DescriptionPanel.Visibility = Visibility.Visible;

            // 清空之前的段落
            DescriptionPanel.Children.Clear();

            // 按 \n\n 或 \n 拆分段落
            var paragraphs = evt.Description
                .Split(new[] { "\n\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList();

            foreach (var (para, index) in paragraphs.Select((p, i) => (p, i)))
            {
                if (index > 0)
                {
                    // 段落间距
                    var spacer = new System.Windows.Shapes.Rectangle
                    {
                        Height = 6,
                        Width = 1
                    };
                    DescriptionPanel.Children.Add(spacer);
                }

                var tb = new System.Windows.Controls.TextBlock
                {
                    Text = para,
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI, Microsoft YaHei, Segoe UI"),
                    FontSize = 12,
                    LineHeight = 18,
                    Foreground = (System.Windows.Media.Brush)FindResource("TextSecondaryBrush"),
                    TextWrapping = System.Windows.TextWrapping.Wrap,
                    TextAlignment = System.Windows.TextAlignment.Justify,
                };
                DescriptionPanel.Children.Add(tb);
            }
        }
        else
        {
            DescSeparator.Visibility = Visibility.Collapsed;
            DescriptionPanel.Visibility = Visibility.Collapsed;
        }

        // 先 Show 以获取实际尺寸，然后延迟定位（确保布局完成）
        Show();

        Dispatcher.Invoke(() => UpdatePosition(mainPanel),
            System.Windows.Threading.DispatcherPriority.Loaded);
    }

    /// <summary>
    /// 更新位置到主面板左侧，底部对齐
    /// </summary>
    public void UpdatePosition(Window mainPanel)
    {
        if (!IsVisible || mainPanel == null) return;

        // 主面板的位置和尺寸
        double mainLeft = mainPanel.Left;
        double mainTop = mainPanel.Top;
        double mainHeight = mainPanel.ActualHeight;
        double mainBottom = mainTop + mainHeight;

        // 屏幕工作区
        var screen = SystemParameters.WorkArea;

        // 详情窗口定位到主面板左侧，间距 8px
        Left = mainLeft - ActualWidth - 8;

        // 确保 Left 不超出屏幕左边界
        if (Left < screen.Left) Left = screen.Left;

        // 底部对齐主面板底部
        double targetTop = mainBottom - ActualHeight;

        // 确保不超出屏幕上方
        if (targetTop < screen.Top) targetTop = screen.Top;

        // 确保不超出屏幕下方
        double targetBottom = targetTop + ActualHeight;
        if (targetBottom > screen.Bottom)
        {
            targetTop = screen.Bottom - ActualHeight;
        }

        // 最终兜底：如果窗口仍然太高（描述超长），强制截断
        if (targetTop + ActualHeight > screen.Bottom)
        {
            // 极端情况：窗口高度超过屏幕可用空间，强制缩小
            Height = screen.Bottom - targetTop;
        }

        Top = targetTop;
    }
}
