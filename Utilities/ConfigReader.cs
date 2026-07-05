using Microsoft.Extensions.Configuration;

namespace SauceDemoAutomation.Utilities
{
    public class ConfigReader
    {
        private readonly IConfiguration configuration;

        public ConfigReader()
        {
            configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public string GetProperty(string key)
        {
            return configuration[key]!;
        }
    }
}