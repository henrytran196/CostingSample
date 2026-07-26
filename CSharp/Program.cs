using System.Globalization;
using System.Text.Json;

namespace CostingSample;

public static class Program
{
    public static int Main()
    {
        try
        {
            var dataDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../data"));
            var inputPath = Path.Combine(dataDirectory, "sample-data.json");
            var outputPath = Path.Combine(dataDirectory, "output.json");
            var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };
            var input = JsonSerializer.Deserialize<CostingInput>(File.ReadAllText(inputPath), options)
                ?? throw new InvalidDataException("Input JSON was empty.");
            var output = new CostAllocator().Allocate(input);
            File.WriteAllText(outputPath, JsonSerializer.Serialize(output, options));
            var us = CultureInfo.GetCultureInfo("en-US");
            Console.WriteLine("Activity Based Costing Sample");
            Console.WriteLine($"Loaded {output.Shipments.Count} shipments.");
            Console.WriteLine("Allocation completed successfully.");
            Console.WriteLine($"Total revenue: {output.Totals.Revenue.ToString("C", us)}");
            Console.WriteLine($"Total allocated cost: {output.Totals.AllocatedCost.ToString("C", us)}");
            Console.WriteLine($"Total profit: {output.Totals.Profit.ToString("C", us)}");
            Console.WriteLine($"Results written to: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Cost allocation failed: {ex.Message}");
            return 1;
        }
    }
}
