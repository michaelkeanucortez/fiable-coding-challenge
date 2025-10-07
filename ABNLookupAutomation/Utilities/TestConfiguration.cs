namespace ABNLookupAutomation.Utilities
{
    public static class TestConfiguration
    {
        public static bool IsHeadless => GetConfigValue("HEADLESS", "false").ToLower() == "true";
        public static int SlowMotion => int.Parse(GetConfigValue("SLOW_MOTION", "0"));
        public static float BrowserTimeout => float.Parse(GetConfigValue("BROWSER_TIMEOUT", "30000"));
        public static float DefaultTimeout => float.Parse(GetConfigValue("DEFAULT_TIMEOUT", "30000"));
        public static int ViewportWidth => int.Parse(GetConfigValue("VIEWPORT_WIDTH", "1920"));
        public static int ViewportHeight => int.Parse(GetConfigValue("VIEWPORT_HEIGHT", "1080"));
        public static string BaseUrl => GetConfigValue("BASE_URL", "https://abr.business.gov.au/");
        public static string ReportsPath => GetConfigValue("REPORTS_PATH", Path.Combine(Directory.GetCurrentDirectory(), "Reports"));
        public static string ScreenshotsPath => GetConfigValue("SCREENSHOTS_PATH", Path.Combine(Directory.GetCurrentDirectory(), "Screenshots"));

        private static string GetConfigValue(string key, string defaultValue)
        {
            // First check environment variables
            var envValue = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrEmpty(envValue))
                return envValue;

            // Then check app settings or config files if needed
            // For now, return default value
            return defaultValue;
        }
    }
}