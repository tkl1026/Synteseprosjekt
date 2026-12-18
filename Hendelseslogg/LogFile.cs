public class LogFile
{
    public List<LogEntry> Read(string path, out int skipped)
    {
        List<LogEntry> entries = new List<LogEntry>();
        skipped = 0;

        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            LogEntry? entry = LogEntry.Parse(line);
            if (entry == null)
            {
                skipped++;
            }

            else
            {
                entries.Add(entry);
            }
        }

        return entries;
    }

    public void WriteReport(string path, string text)
    {
        File.WriteAllText(path, text);
    }
}