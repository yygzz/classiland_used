namespace DutyRoster.Models;

public class DutyRosterSettings
{
    public DateTime StartDate { get; set; } = GetDefaultStartDate();

    public string WeekdayLabels { get; set; } = "周一,周二,周三,周四,周五";

    public bool ShowFullWeek { get; set; } = true;

    private static DateTime GetDefaultStartDate()
    {
        var today = DateTime.Now.Date;
        var offset = ((int)today.DayOfWeek + 6) % 7;
        return today.AddDays(-offset);
    }
}