namespace GreenCycle.DataGen.Import;

public sealed record ImportReport(int TotalRows, int ImportedRows, int BadRows);

public static class CsvImporter
{
    public static ImportReport ImportWeighings(string csvPath)
    {
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"Missing file: {csvPath}");
            return new ImportReport(0, 0, 0);
        }

        int total = 0, ok = 0, bad = 0;
        int lineNo = 0;

        foreach (var line in File.ReadLines(csvPath))
        {
            lineNo++;
            if (lineNo == 1 || string.IsNullOrWhiteSpace(line))
                continue;

            total++;
            var parts = line.Split(',');
            if (parts.Length < 5 || !double.TryParse(parts[4], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var kg) || kg < 0)
            {
                bad++;
                Console.Error.WriteLine($"[WARN] Line {lineNo}: invalid weighing row -> {line}");
                continue;
            }

            ok++;
        }

        return new ImportReport(total, ok, bad);
    }
}