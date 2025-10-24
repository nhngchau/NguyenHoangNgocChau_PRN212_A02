using Microsoft.Extensions.Configuration;
using System.IO;

namespace NguyenHoangNgocChauWPF.Helpers
{
    // Make the class static if all members are static
    public static class AppConfigHelper
    {
        private static IConfigurationRoot _config;

        // Static constructor runs once to load the config
        static AppConfigHelper()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            _config = builder.Build();
        }

        // Method to get connection string (already exists)
        public static string GetConnectionString(string name = "FUMiniHotelManagementDB") // Use correct default name if needed
        {
            return _config.GetConnectionString(name);
        }

        // Method to get any setting (already exists)
        public static string GetSetting(string key)
        {
            return _config[key] ?? string.Empty;
        }

        // --- ADD THESE TWO METHODS ---

        // Method specifically for Admin Email
        public static string GetAdminEmail()
        {
            // Uses the GetSetting method to retrieve the value
            return GetSetting("AdminAccount:Email");
        }

        // Method specifically for Admin Password
        public static string GetAdminPassword()
        {
            // Uses the GetSetting method to retrieve the value
            return GetSetting("AdminAccount:Password");
        }
        // --- END ADD ---
    }
}