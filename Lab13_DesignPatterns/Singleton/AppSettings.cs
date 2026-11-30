using System;

namespace Lab13_DesignPatterns.Singleton
{
    // Singleton Design Pattern (Creational)
    // One shared AppSettings object for the whole application.
    public class AppSettings
    {
        // 1. Static instance - shared by the whole class
        private static AppSettings? instance;

        // Lock object keeps the Singleton safe when multiple threads call GetInstance()
        private static readonly object padlock = new object();

        // Settings stored in the single shared object
        public string Theme { get; set; } = "Light";
        public string Language { get; set; } = "English";

        // 2. Private constructor - "new AppSettings()" is not possible outside this class
        private AppSettings()
        {
            Console.WriteLine("App settings loaded.");
        }

        // 3. Public static method - global access point to the single instance
        public static AppSettings GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new AppSettings();
                }
                return instance;
            }
        }

        public void ShowSettings()
        {
            Console.WriteLine($"Current settings -> Theme: {Theme}, Language: {Language}");
        }
    }
}
