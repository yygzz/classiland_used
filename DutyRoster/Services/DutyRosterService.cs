namespace DutyRoster.Services;

public class DutyRosterService
{
    private static readonly int[] TipRotation = { 5, 1, 2, 3, 4 };

    private static DateTime GetMondayOfWeek(DateTime date)
    {
        var offset = ((int)date.DayOfWeek + 6) % 7;
        return date.Date.AddDays(-offset);
    }

    public static int[] GetWeekSchedule(DateTime startDate, DateTime targetDate)
    {
        var monday = GetMondayOfWeek(targetDate);

        var daysSinceStart = (monday - startDate.Date).Days;
        var weekNumber = Math.Max(0, daysSinceStart / 7);

        var previousWeekTip = weekNumber == 0
            ? 1
            : TipRotation[(weekNumber - 1) % TipRotation.Length];

        var currentTip = TipRotation[weekNumber % TipRotation.Length];

        var mondayGroup = previousWeekTip;
        var fridayGroup = currentTip;

        var remaining = new List<int> { 1, 2, 3, 4, 5 };
        remaining.Remove(mondayGroup);
        remaining.Remove(fridayGroup);
        remaining.Sort();

        return new[]
        {
            mondayGroup,
            remaining[0],
            remaining[1],
            remaining[2],
            fridayGroup
        };
    }

    public static int GetCurrentWeekNumber(DateTime startDate, DateTime targetDate)
    {
        var monday = GetMondayOfWeek(targetDate);
        var daysSinceStart = (monday - startDate.Date).Days;
        var weekNumber = daysSinceStart / 7 + 1;
        return Math.Max(1, weekNumber);
    }

    public static int GetTodayDutyGroup(DateTime startDate, DateTime today)
    {
        var schedule = GetWeekSchedule(startDate, today);
        var dayIndex = (int)today.DayOfWeek - 1;

        if (today.DayOfWeek == DayOfWeek.Sunday)
            dayIndex = 6;

        if (dayIndex < 0 || dayIndex > 4)
            return -1;

        return schedule[dayIndex];
    }

    public static string[] GetWeekdayNames()
    {
        return new[] { "周一", "周二", "周三", "周四", "周五" };
    }
}