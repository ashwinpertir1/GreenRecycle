using System.Text;

namespace GreenCycle.DataGen.Generation;

public static class ItemCatalogGenerator
{
    private static readonly Dictionary<string, string[]> BaseItems = new()
    {
        ["Paper"] = ["old newspaper", "cardboard box", "office paper", "magazine stack", "kraft bag", "notebook"],
        ["Plastic"] = ["plastic bottle", "pet water bottle", "milk pouch", "detergent jug", "food container", "carry bag"],
        ["Metal"] = ["steel dabba", "aluminum can", "tin box", "copper wire", "iron scrap", "foil wrap"],
        ["Glass"] = ["glass jar", "beer bottle", "broken mirror", "jam bottle", "medicine vial", "window pane"],
        ["EWaste"] = ["broken mixie", "old charger", "dead keyboard", "usb cable", "feature phone", "power bank"],
        ["Organic"] = ["vegetable peel", "garden leaves", "tea residue", "fruit scrap", "coconut shell", "coffee ground"]
    };

    private static readonly string[] Prefixes = ["", "old ", "used ", "dirty ", "crushed ", "small ", "big "];

    public static int WriteItemsCsv(string outputPath, int seed, int targetCount = 600)
    {
        var dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        var rng = new Random(seed);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rows = new List<(string Text, string Category)>(targetCount);

        var categories = BaseItems.Keys.ToArray();
        int guard = 0;

        while (rows.Count < targetCount && guard++ < targetCount * 25)
        {
            var category = categories[rng.Next(categories.Length)];
            var baseTerm = BaseItems[category][rng.Next(BaseItems[category].Length)];
            var prefix = Prefixes[rng.Next(Prefixes.Length)];
            var candidate = Mutate(prefix + baseTerm, rng);

            if (seen.Add(candidate))
                rows.Add((candidate, category));
        }

        using var writer = new StreamWriter(outputPath, append: false, Encoding.UTF8);
        writer.WriteLine("RawItemText,Category");
        foreach (var (text, category) in rows)
            writer.WriteLine($"{EscapeCsv(text)},{EscapeCsv(category)}");

        return rows.Count;
    }

    private static string Mutate(string input, Random rng)
    {
        var s = input.ToLowerInvariant();
        return rng.Next(5) switch
        {
            0 => s.Replace("paper", "papr").Replace("box", "bord box"),
            1 => s.Replace("plastic", "plastik").Replace("bottle", "botle"),
            2 => s.Replace("cardboard", "cardbord"),
            3 => s + (rng.Next(2) == 0 ? "s" : ""),
            _ => s
        };
    }

    private static string EscapeCsv(string value) =>
        value.Contains(',') || value.Contains('"') ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}