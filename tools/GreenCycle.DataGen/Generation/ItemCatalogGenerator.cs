using System.Globalization;
using System.Text;

using GreenCycle.DataGen.Options;

using Microsoft.Extensions.Options;

namespace GreenCycle.DataGen.Generation;

public sealed class ItemCatalogGenerator
{
    private readonly DataGenOptions _options;

    private static readonly (string Category, string[] BaseItems)[] Categories =
    [
        ("Paper", ["newspaper", "cardboard box", "magazine", "office paper", "notebook"]),
        ("Plastic", ["plastic bottle", "pet container", "milk jug", "packaging film", "detergent bottle"]),
        ("Metal", ["aluminium can", "tin can", "steel scrap", "foil tray", "wire bundle"]),
        ("Glass", ["glass jar", "beverage bottle", "broken pane", "amber vial", "cosmetic jar"]),
        ("E-Waste", ["old charger", "usb cable", "AA battery", "feature phone", "circuit board"])
    ];

    private static readonly Dictionary<string, string[]> SpellingMutations = new(StringComparer.OrdinalIgnoreCase)
    {
        ["cardboard"] = ["cardbord", "cardboad"],
        ["plastic"] = ["plastik", "plastc"],
        ["bottle"] = ["botle", "bottel"],
        ["newspaper"] = ["newspapar", "newspr"],
        ["container"] = ["containr", "contaner"],
        ["aluminium"] = ["aluminum", "alumnum"],
        ["beverage"] = ["bevrage", "beverge"],
        ["packaging"] = ["packging", "pakaging"]
    };

    public ItemCatalogGenerator(IOptions<DataGenOptions> options)
    {
        _options = options.Value;
    }

    public void Generate(int seed = 42)
    {
        var rng = new Random(seed);
        var path = _options.ItemsCsvPath;
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        using var writer = new StreamWriter(path, false, utf8NoBom);
        writer.WriteLine("item_id,category,raw_label,canonical_label,is_typo");

        var id = 1;
        foreach (var (category, items) in Categories)
        {
            foreach (var item in items)
            {
                writer.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "ITM-{0:D4},{1},{2},{2},false",
                    id++,
                    category,
                    item));

                var mutated = ApplySpellingMutation(item, rng);
                if (!string.Equals(mutated, item, StringComparison.Ordinal))
                {
                    writer.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "ITM-{0:D4},{1},{2},{3},true",
                        id++,
                        category,
                        mutated,
                        item));
                }
            }
        }
    }

    private static string ApplySpellingMutation(string item, Random rng)
    {
        var tokens = item.Split(' ');
        for (var i = 0; i < tokens.Length; i++)
        {
            if (SpellingMutations.TryGetValue(tokens[i], out var variants) && variants.Length > 0)
            {
                tokens[i] = variants[rng.Next(variants.Length)];
                return string.Join(' ', tokens);
            }
        }

        return item;
    }
}