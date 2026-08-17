namespace Game.UI
{
    using System;

    /// <summary>
    /// Countdown formatting that drops the units too large to matter, so a timer stays readable
    /// in a narrow label: "2d 04h", then "04h 30m", then "30m 12s".
    /// </summary>
    public static class TimeFormatter
    {
        public static string FormatTime(TimeSpan time)
        {
            if (time.TotalDays >= 1)
                return time.ToString(@"dd\d\ hh\h");

            return time.ToString(time.TotalHours >= 1 ? @"hh\h\ mm\m" : @"mm\m\ ss\s");
        }
    }
}
