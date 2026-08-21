namespace DayCount.Internal;

internal static class DateMath
{
    public static bool IsLeapYear(int year) => DateTime.IsLeapYear(year);

    public static int DaysInYear(int year) => IsLeapYear(year) ? Constants.DaysInLeapYear : Constants.DaysInStandardYear;

    public static int DaysInMonth(int year, int month) => DateTime.DaysInMonth(year, month);

    public static bool IsLastDayOfMonth(DateOnly date) => date.Day == DaysInMonth(date.Year, date.Month);

    public static bool IsLastDayOfFebruary(DateOnly date) =>
        date.Month == Constants.February && IsLastDayOfMonth(date);

    /// Signed actual calendar days from start to end.
    public static int ActualDays(DateOnly start, DateOnly end) => end.DayNumber - start.DayNumber;

    /// Count of 29 February occurrences in the half-open interval (start, end], for ordered start &lt;= end.
    public static int LeapDaysAfter(DateOnly start, DateOnly end)
    {
        var count = 0;
        for (var year = start.Year; year <= end.Year; year++)
        {
            if (!IsLeapYear(year))
            {
                continue;
            }

            var leapDay = new DateOnly(year, Constants.February, Constants.Day29);
            if (leapDay > start && leapDay <= end)
            {
                count++;
            }
        }

        return count;
    }
}
