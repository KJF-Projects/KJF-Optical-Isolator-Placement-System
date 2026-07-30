using System;
using System.IO;

public class LogHelper
{
    private static readonly object _lock = new object();
    private static TextWriter _currentWriter;
    private static string _currentFileName;
    private static DateTime _fileCreateTime;
    private static long _fileSize;
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error
    }
    // 初始化日志文件
    public static void Init()
    {
        lock (_lock)
        {
            if (_currentWriter == null)
            {
                CreateNewLogFile();
            }
        }
    }
    private static void CreateNewLogFile()
    {
        string filePath = GetLogFileName();
        _currentWriter = new StreamWriter(filePath, append: true);
        _currentFileName = filePath;
        _fileCreateTime = DateTime.Now;
        _fileSize = 0;
    }
    // 获取日志文件名，包含日期
    private static string GetLogFileName()
    {
        return $"loger_{DateTime.Today:yyyyMMdd}_{DateTime.Now:HHmmss}.log";
    }
    public static void Log(LogLevel level, string message)
    {
        lock (_lock)
        {
            CheckAndSwitchFile();
            _currentWriter.WriteLine($"{GetLevelPrefix(level)}{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")} {message}");
            _fileSize += message.Length + Environment.NewLine.Length;
        }
    }
    private static string GetLevelPrefix(LogLevel level)
    {
        switch (level)
        {
            case LogLevel.Debug: return "[DEBUG] ";
            case LogLevel.Info: return "[INFO] ";
            case LogLevel.Warning: return "[WARNING] ";
            case LogLevel.Error: return "[ERROR] ";
            default: return "";
        }
    }

    private static void CheckAndSwitchFile()
    {
        // 检查文件大小是否超过10MB
        if (_fileSize >= 10 * 1024 * 1024)
        {
            SwitchLogFile();
        }
        // 检查是否需要每天重新生成文件
        DateTime now = DateTime.Now;
        if (now.Date > _fileCreateTime.Date)
        {
            SwitchLogFile();
        }
    }

    private static void SwitchLogFile()
    {
        if (_currentWriter != null)
        {
            _currentWriter.Close();
        }
        CreateNewLogFile();
        // 可以选择删除旧的日志文件，根据需要实现
        DeleteOldLogFile(_currentFileName);
    }

    private static void DeleteOldLogFile(string filePath)
    {
        try
        {
            File.Delete(filePath);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Failed to delete old log file: {ex.Message}");
        }
    }
    //Logger.Log(Logger.LogLevel.Info, $"This is log message {i}.");
}