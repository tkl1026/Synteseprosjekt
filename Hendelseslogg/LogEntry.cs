public class LogEntry
{
    public string Level { get; }
    public string Source { get; }
    public string Message { get; }

    public LogEntry(string level, string source, string messsage)
    {
        Level = level;
        Source = source;
        Message = messsage;
    }

    public static LogEntry? Parse(string line)
    {
        string[] parts = line.Split('|', 3);
        if (parts.Length != 3)
        {
            return null;
        }

        string level = parts[0].Trim().ToUpper();
        if (level != "INFO" && level != "WARNING" && level != "ERROR")
        {
            return null;
        }

        return new LogEntry(level, parts[1].Trim(), parts[2].Trim());
    }

    public override string ToString()
    {
        return $"[{Level}] {Source}: {Message}";
    }
}