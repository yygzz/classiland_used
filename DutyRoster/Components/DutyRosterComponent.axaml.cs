using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using DutyRoster.Models;
using DutyRoster.Services;

namespace DutyRoster.Components;

[ComponentInfo(
    "D2E8F1A3-5B6C-4D7E-9F0A-1B2C3D4E5F6A",
    "值日排班表",
    "\uE8F1",
    "显示本周值日排班情况，支持五组\"周五tip\"轮换规则"
)]
public partial class DutyRosterComponent : ComponentBase<DutyRosterSettings>
{
    private DispatcherTimer _timer = null!;

    public DutyRosterComponent()
    {
        InitializeComponent();
    }

    protected override void OnLoaded()
    {
        base.OnLoaded();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMinutes(1)
        };
        _timer.Tick += (_, _) => RefreshDisplay();
        _timer.Start();

        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        var today = DateTime.Now;
        var mondayOffset = ((int)today.DayOfWeek + 6) % 7;
        var defaultStartDate = today.Date.AddDays(-mondayOffset);
        var startDate = Settings?.StartDate ?? defaultStartDate;

        var schedule = DutyRosterService.GetWeekSchedule(startDate, today);
        var weekNumber = DutyRosterService.GetCurrentWeekNumber(startDate, today);

        WeekNumberText.Text = weekNumber.ToString();

        var texts = new[] { MonText, TueText, WedText, ThuText, FriText };
        var cells = new[] { MonCell, TueCell, WedCell, ThuCell, FriCell };

        for (var i = 0; i < 5; i++)
        {
            texts[i].Text = $"{schedule[i]}组";
            cells[i].Background = new SolidColorBrush(Color.Parse("#20FFFFFF"));
        }

        var dayOfWeek = today.DayOfWeek;
        if (dayOfWeek >= DayOfWeek.Monday && dayOfWeek <= DayOfWeek.Friday)
        {
            var todayIndex = (int)dayOfWeek - 1;
            cells[todayIndex].Background = new SolidColorBrush(Color.Parse("#50FFD700"));
        }
    }
}