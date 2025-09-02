using System;

public static class Logger
{
    public static void LogMessage(string message)
    {
        Console.WriteLine($"[{DateTime.Now}] {message}");
    }
}

class Program
{
    static void Main()
    {
        Logger.LogMessage("Application started.");

        Logger.LogMessage("Performing a task...");

        Logger.LogMessage("Task completed successfully.");

        Logger.LogMessage("Application ended.");
    }
}
