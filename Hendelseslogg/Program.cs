string path = "events.txt";

LogFile file = new LogFile();
LogAnalyser analyser = new LogAnalyser();

if (!File.Exists(path))
{
    Console.WriteLine($"File '{path}' not found.");
    return;
}

analyser.AddRange(file.Read(path, out int skipped));
Console.WriteLine($"Loaded {analyser.GetAll().Count} entries, skipped {skipped} invalid line(s).");

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("1 - Show all");
    Console.WriteLine("2 - Filter by level");
    Console.WriteLine("3 - Filter by source");
    Console.WriteLine("4 - Search message");
    Console.WriteLine("5 - Sort by source");
    Console.WriteLine("6 - Statistics");
    Console.WriteLine("7 - Write report.txt");
    Console.WriteLine("8 - Quit");
    Console.Write("Choice: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Please enter a number.");
        continue;
    }

    switch (choice)
    {
        case 1: Print(analyser.GetAll()); break;
        case 2: Print(analyser.FilterByLevel(Ask("Level: "))); break;
        case 3: Print(analyser.FilterBySource(Ask("Source: "))); break;
        case 4: Print(analyser.Search(Ask("Text: "))); break;
        case 5: Print(analyser.SortBySource()); break;
        case 6: Console.WriteLine(analyser.BuildStatistics()); break;
        case 7: WriteReport(); break;
        case 8: running = false; break;
        default: Console.WriteLine("Unknown choice."); break;
    }
}

string Ask(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? "";
}

void Print(List<LogEntry> list)
{
    if (list.Count == 0)
    {
        Console.WriteLine("No entries found.");
        return;
    }

    foreach (LogEntry entry in list)
    {
        Console.WriteLine(entry);
    }
}

void WriteReport()
{
    try
    {
        file.WriteReport("report.txt", "LOG REPORT\n\n" + analyser.BuildStatistics());
        Console.WriteLine("Report written to report.txt.");
    }
    catch (IOException)
    {
        Console.WriteLine("Could not write report.txt.");
    }
}