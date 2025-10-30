using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp21
{
    public static class Settings
    {
        private static readonly string ConfigurationFilePath;

        static Settings()
        {
            ConfigurationFilePath = "config.json";
        }

        public static void DisplayConfigurationPath()
        {
            Console.WriteLine($"Configuration file path: {ConfigurationFilePath}");
        }
    }
}
