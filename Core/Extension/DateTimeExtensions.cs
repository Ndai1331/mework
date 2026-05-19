namespace Core.Extension
{
    public static class DateTimeExtensions
    {

        public static string ToDate(this DateTime datetime)
        {
            return $"{datetime:dd-MM-yyyy}";
        }

        public static uint ToDoUInt32DateTime(this DateTime dateTime)
        {
            DateTime startTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
            TimeSpan currTime = dateTime - startTime;
            uint time_t = Convert.ToUInt32(Math.Abs(currTime.TotalSeconds));
            return time_t;
        }

        public static string ToRelativeTime(this DateTime lastUpdated)
        {
            var timeSpan = DateTime.Now - lastUpdated;

            if (timeSpan.TotalSeconds < 60)
                return $"{(int)timeSpan.TotalSeconds} giây trước";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} phút trước";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} giờ trước";
            if (timeSpan.TotalDays < 30)
                return $"{(int)timeSpan.TotalDays} ngày trước";
            if (timeSpan.TotalDays < 365)
                return $"{(int)(timeSpan.TotalDays / 30)} tháng trước";

            return $"{(int)(timeSpan.TotalDays / 365)} năm trước";
        }

        public static string ToTimeString(this TimeSpan value)
        {
            var totalHour = Math.Abs((long)value.TotalHours);
            var totalMinute = Math.Abs(value.Minutes);
            var totalSecond = Math.Abs(value.Seconds);

            bool isNegative = value.Ticks < 0;

            return $"{(isNegative ? "-" : "")}{totalHour:D2}:{totalMinute:D2}:{totalSecond:D2}";
        }
    }
}