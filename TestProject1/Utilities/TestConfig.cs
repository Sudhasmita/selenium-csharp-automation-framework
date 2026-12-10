using System.Text.Json;
using TestProject1.Utilities;

namespace TestProject1.Utilities
{
    public static class TestConfig
    {
        private static readonly JsonElement Root = Load();

        private static JsonElement Load()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            return doc.RootElement.Clone();
        }

        // Environment variables override the file (useful for CI and secrets)
        public static string BaseUrl =>
            Environment.GetEnvironmentVariable("BASE_URL") ?? Root.GetProperty("BaseUrl").GetString()!;

        public static string ApiBaseUrl =>
            Environment.GetEnvironmentVariable("API_BASE_URL") ?? Root.GetProperty("ApiBaseUrl").GetString()!;

        public static int WaitSeconds => Root.GetProperty("WaitSeconds").GetInt32();

        public static string Username =>
            Environment.GetEnvironmentVariable("TEST_USERNAME")
            ?? Root.GetProperty("Users").GetProperty("Standard").GetProperty("Username").GetString()!;

        public static string Password =>
            Environment.GetEnvironmentVariable("TEST_PASSWORD")
            ?? Root.GetProperty("Users").GetProperty("Standard").GetProperty("Password").GetString()!;
    }
}