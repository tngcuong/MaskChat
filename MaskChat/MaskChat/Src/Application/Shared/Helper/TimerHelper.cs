namespace MaskChat.Src.Application.Shared.Helper
{
    static class TimerHelper
    {
        public static DateTime Utc7Now => GetUtcPlus7Now();
        private static DateTime GetUtcPlus7Now()
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "SE Asia Standard Time" : "Asia/Ho_Chi_Minh"
            );
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
        }
    }
}
