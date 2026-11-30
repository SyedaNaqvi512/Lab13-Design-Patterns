using System;

namespace Lab13_DesignPatterns.Singleton
{
    public static class SingletonDemo
    {
        public static void Run()
        {
            Console.WriteLine("========== SINGLETON DESIGN PATTERN ==========");

            // Settings screen asks for the settings object
            AppSettings settingsScreen = AppSettings.GetInstance();

            // Home screen asks for the settings object too
            AppSettings homeScreen = AppSettings.GetInstance();

            // Change the theme through the first reference
            settingsScreen.Theme = "Dark";
            settingsScreen.Language = "Urdu";

            // The second reference sees the same change, because it is the same object
            Console.WriteLine("Settings screen changed the theme and language.");
            homeScreen.ShowSettings();

            Console.WriteLine("Are both references the same object? " + ReferenceEquals(settingsScreen, homeScreen));
            Console.WriteLine();
        }
    }
}
