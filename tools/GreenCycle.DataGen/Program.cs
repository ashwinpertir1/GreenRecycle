using GreenCycle.DataGen.Generation;
using GreenCycle.DataGen.Import;
using GreenCycle.DataGen.Options;
using GreenCycle.DataGen.Reporting;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: true);
builder.Services.Configure<DataGenOptions>(builder.Configuration.GetSection(DataGenOptions.SectionName));
builder.Services.AddTransient<PickupHistoryGenerator>();

using var host = builder.Build();
var options = host.Services.GetRequiredService<IOptions<DataGenOptions>>().Value;

if (args.Length == 0)
{
    Console.WriteLine("Usage: generate --seed 42 --out data/generated | import <weighings.csv>");
    return 1;
}

switch (args[0])
{
    case "generate":
        int seed = GetIntArg(args, "--seed", 42);
        string outDir = GetStringArg(args, "--out", "data/generated");

        int itemCount = ItemCatalogGenerator.WriteItemsCsv(options.ItemsCsvPath, seed, 600);
        var generator = host.Services.GetRequiredService<PickupHistoryGenerator>();
        var records = generator.Generate(seed, outDir, options);

        Console.WriteLine($"Wrote {itemCount} items to {options.ItemsCsvPath} and generated {outDir}.");
        LinqSummaryPrinter.Print(records);
        return 0;

    case "import":
        string path = args.Length > 1 ? args[1] : "data/generated/weighings.csv";
        var report = CsvImporter.ImportWeighings(path);
        Console.WriteLine($"Import complete: total={report.TotalRows}, ok={report.ImportedRows}, bad={report.BadRows}");
        return 0;

    default:
        Console.Error.WriteLine($"Unknown command: {args[0]}");
        return 1;
}

static int GetIntArg(string[] args, string name, int fallback)
{
    int idx = Array.IndexOf(args, name);
    return (idx >= 0 && idx + 1 < args.Length && int.TryParse(args[idx + 1], out var v)) ? v : fallback;
}

static string GetStringArg(string[] args, string name, string fallback)
{
    int idx = Array.IndexOf(args, name);
    return (idx >= 0 && idx + 1 < args.Length) ? args[idx + 1] : fallback;
}