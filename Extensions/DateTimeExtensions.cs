namespace RS.Utilities.Extensions;
public static class DateTimeExtensions
{
    // Check if a DateTime is a weekend
    public static bool IsWeekend(this DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    // Get the start of the day (midnight)
    public static DateTime StartOfDay(this DateTime date)
    {
        return date.Date;
    }

    // Get the end of the day (last millisecond)
    public static DateTime EndOfDay(this DateTime date)
    {
        return date.Date.AddDays(1).AddTicks(-1);
    }
    public static DateTime GetDateTimeByTimeZone(string timeZone)
    {
        TimeZoneInfo timeZoneInfo =TimeZoneInfo.FindSystemTimeZoneById(
            string.IsNullOrWhiteSpace(timeZone)
            ? "Eastern Standard Time"
            : timeZone
            );

        DateTime UsDate = TimeZoneInfo.ConvertTimeFromUtc(TimeZoneInfo.ConvertTimeToUtc(DateTime.UtcNow), timeZoneInfo);
        return UsDate;
    }
    public static DateTime GetCampaginTime_TimeZoneWise(DateTime scheduleDate, string otherTimeZone)
    {
        //  string _otherTimeZone = string.Empty;
        // _otherTimeZone = "Pacific Standard Time";
        // _otherTimeZone = "Central Standard Time";
        // _otherTimeZone = "Alaskan Standard Time";
        // DateTime dateNow = DateTime.Now;
        //SERVER Time
        if (otherTimeZone == "Eastern Standard Time" && otherTimeZone == "Atlantic Standard Time")
        {
            return scheduleDate;
        }
        TimeZoneInfo EST_infotime = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        DateTime estDate = TimeZoneInfo.ConvertTimeFromUtc(TimeZoneInfo.ConvertTimeToUtc(scheduleDate), EST_infotime);
        TimeZoneInfo OTHER_TimeZone_infotime = TimeZoneInfo.FindSystemTimeZoneById(otherTimeZone);
        DateTime otherSend_ScheduleDateTime = TimeZoneInfo.ConvertTimeFromUtc(TimeZoneInfo.ConvertTimeToUtc(scheduleDate), OTHER_TimeZone_infotime);
        return otherSend_ScheduleDateTime;
       
    }
    public static string TimeConversionTo24Hours(string time)
    {
        try
        {
            if (time.ToLower().Contains("am") || time.ToLower().Contains("pm"))
            {
                return DateTime.Parse(time).ToString("HH:mm");
            }
            return time;
        }
        catch
        {

            return time;
        }


    }
}

