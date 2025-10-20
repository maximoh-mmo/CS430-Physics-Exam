using System.IO;
using UnityEngine;

public static class DebugFileLogger
{
    private static StreamWriter _writer;

    static DebugFileLogger()
    {
        string folder = Path.Combine(Application.persistentDataPath, "Logs");
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var logFilePath1 = Path.Combine(folder, $"Vehicle_Debugging_{System.DateTime.Now:yyyyMMdd_HHmmss}.log");
        _writer = new StreamWriter(logFilePath1, append: false);
        _writer.AutoFlush = true;
    }

    public static void Log(string msg)
    {
        if (_writer == null) return;
        string timestamp = Time.time.ToString("F3");
        _writer.WriteLine($"[{timestamp}] {msg}");
    }

    public static void Close()
    {
        _writer?.Close();
        _writer = null;
    }
}