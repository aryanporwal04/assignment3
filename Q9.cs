using System;

public static class AppConfig
{
    public static string ConnectionString { get; set; } = "Server=myServer;Database=myDB;User Id=myUser;Password=myPassword;";
    public static string AppName { get; set; } = "Student Portal";
    public static int TimeoutSeconds { get; set; } = 30;

    public static void DisplayConfiguration()
    {
        Console.WriteLine($"Application Name: {AppName}");
        Console.WriteLine($"Connection String: {ConnectionString}");
        Console.WriteLine($"Timeout: {TimeoutSeconds}s");
    }
}

class Program9
{
    static void Main9()
    {
        // Attempting to write: AppConfig config = new AppConfig(); will throw a compilation error.
        AppConfig.DisplayConfiguration();
    }
}