using GreenCycle.DataGen.Generation;
using GreenCycle.DataGen.Import;
using GreenCycle.DataGen.Options;
using GreenCycle.DataGen.Reporting;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

builder.Services
    .AddOptions<DataGenOptions>()
    .Bind(builder.Configuration.GetSection(DataGenOptions.SectionName));

builder.Services.AddSingleton<ItemCatalogGenerator>();
builder.Services.AddSingleton<PickupHistoryGenerator>();
builder.Services.AddSingleton<CsvImporter>();
builder.Services.AddSingleton<LinqSummaryPrinter>();

using var host = builder.Build();

if (args.Length == 0)
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  generate --seed <int> --out <dir>");
    Console.WriteLine("  import <path-to-weighings.csv>");
    return 1;
}

var command = args[0].ToLowerInvariant();

if (command == "generate")
{
    var seed = 42;
    var outDir = "data/generated";

    for (var i = 1; i < args.Length - 1; i++)
    {
        if (args[i] == "--seed" && int.TryParse(args[i + 1], out var parsedSeed))
        {
            seed = parsedSeed;
        }
        else if (args[i] == "--out")
        {
            outDir = args[i + 1];
        }
    }

    var itemGenerator = host.Services.GetRequiredService<ItemCatalogGenerator>();
    var generator = host.Services.GetRequiredService<PickupHistoryGenerator>();
    var summary = host.Services.GetRequiredService<LinqSummaryPrinter>();

    itemGenerator.Generate(seed);
    generator.Generate(seed, outDir);
    summary.Print(outDir);
    return 0;
}

if (command == "import" && args.Length >= 2)
{
    var importer = host.Services.GetRequiredService<CsvImporter>();
    importer.ImportWeighings(args[1]);
    return 0;
}

Console.Error.WriteLine($"Unknown command: {command}");
return 1;