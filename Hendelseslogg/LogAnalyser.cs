public class LogAnalyser
{
    private List<LogEntry> entries = new List<LogEntry>();

    public void AddRange(List<LogEntry> newEntries)
    {
        entries.AddRange(newEntries);
    }

    public List<LogEntry> GetAll()
    {
        return new List<LogEntry>(entries);
    }

    public List<LogEntry> FilterByLevel(string level)
    {
        return entries.Where(e => e.Level.Equals(level, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<LogEntry> FilterBySource(string source)
    {
        return entries.Where(e => e.Source.Equals(source, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<LogEntry> Search(string text)
    {
        return entries.Where(e => e.Message.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<LogEntry> SortBySource()
    {
        return entries.OrderBy(e => e.Source).ToList();
    }

    public int CountLevel(string level)
    {
        return entries.Count(e => e.Level == level);
    }

    public bool HasErrors()
    {
        return entries.Any(e => e.Level == "ERROR");
    }

    public string BuildStatistics()
    {
        return $"Total: {entries.Count}\n" +
               $"INFO: {CountLevel("INFO")}\n" +
               $"WARNING: {CountLevel("WARNING")}\n" +
               $"ERROR: {CountLevel("ERROR")}\n" +
               $"Contains errors: {(HasErrors() ? "Yes" : "No")}";
    }
}