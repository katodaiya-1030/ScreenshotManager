using System;
using System.IO;

internal sealed class Logger : IDisposable
{
    private static readonly object SyncRoot = new();
    private readonly StreamWriter writer;

    public Logger(string logFolderPath)
    {
        Directory.CreateDirectory(logFolderPath);

        var logFilePath = Path.Combine(logFolderPath, $"ScreenshotManager-{DateTime.Now:yyyyMMdd}.log");
        writer = new StreamWriter(new FileStream(logFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
        {
            AutoFlush = true
        };
    }

    public void Info(string message) => Write("INFO", message);

    public void Warn(string message) => Write("WARN", message);

    public void Error(string message) => Write("ERROR", message);

    public void Error(string message, Exception exception)
    {
        Write("ERROR", message);
        Write("ERROR", exception.ToString());
    }

    private void Write(string level, string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";

        lock (SyncRoot)
        {
            Console.WriteLine(line);
            writer.WriteLine(line);
        }
    }

    public void Dispose()
    {
        writer.Dispose();
    }
}
