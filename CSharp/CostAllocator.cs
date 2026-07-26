namespace CostingSample;

public sealed class CostAllocator
{
    public CostingOutput Allocate(CostingInput input)
    {
        Validate(input);
        var shipments = input.Shipments;
        var costs = input.SharedCosts;
        var tonMiles = shipments.Select(s => s.DistanceMiles * s.WeightTons).ToArray();
        var fuel = AllocateCost(costs.FuelCost, shipments, tonMiles);
        var terminal = AllocateCost(costs.TerminalCost, shipments, shipments.Select(s => s.HandlingHours).ToArray());
        var admin = AllocateCost(costs.AdministrativeCost, shipments, shipments.Select(_ => 1m).ToArray());

        var results = shipments.Select((s, i) =>
        {
            var allocated = fuel[i] + terminal[i] + admin[i];
            var profit = s.Revenue - allocated;
            var margin = s.Revenue == 0 ? 0 : Round(profit / s.Revenue * 100);
            return new ShipmentProfitability(s.ShipmentId, s.Customer, s.Segment, s.Revenue,
                tonMiles[i], fuel[i], terminal[i], admin[i], allocated, profit, margin);
        }).ToArray();

        var revenue = results.Sum(x => x.Revenue);
        var allocatedCost = results.Sum(x => x.TotalAllocatedCost);
        return new CostingOutput(costs, results, new CostingTotals(revenue, fuel.Sum(), terminal.Sum(),
            admin.Sum(), allocatedCost, revenue - allocatedCost));
    }

    private static decimal[] AllocateCost(decimal total, IReadOnlyList<Shipment> shipments, decimal[] weights)
    {
        if (total == 0) return new decimal[weights.Length];
        var weightTotal = weights.Sum();
        var raw = weights.Select(w => w / weightTotal * total).ToArray();
        var rounded = raw.Select(Round).ToArray();
        var difference = total - rounded.Sum();
        var target = Enumerable.Range(0, raw.Length)
            .OrderByDescending(i => raw[i]).ThenBy(i => shipments[i].ShipmentId, StringComparer.Ordinal).First();
        rounded[target] += difference;
        return rounded;
    }

    private static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    private static void Validate(CostingInput? input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.SharedCosts is null) throw new ArgumentException("Shared costs are required.");
        if (input.Shipments is null || input.Shipments.Count == 0) throw new ArgumentException("At least one shipment is required.");
        if (input.SharedCosts.FuelCost < 0 || input.SharedCosts.TerminalCost < 0 || input.SharedCosts.AdministrativeCost < 0)
            throw new ArgumentException("Shared costs cannot be negative.");
        if (input.Shipments.Any(s => s.Revenue < 0 || s.DistanceMiles < 0 || s.WeightTons < 0 || s.HandlingHours < 0))
            throw new ArgumentException("Shipment revenue, distance, weight, and handling hours cannot be negative.");
        if (input.Shipments.GroupBy(s => s.ShipmentId, StringComparer.Ordinal).Any(g => g.Count() > 1))
            throw new ArgumentException("Shipment IDs must be unique.");
        if (input.SharedCosts.FuelCost > 0 && input.Shipments.Sum(s => s.DistanceMiles * s.WeightTons) == 0)
            throw new ArgumentException("Total ton-miles must be greater than zero when fuel cost is positive.");
        if (input.SharedCosts.TerminalCost > 0 && input.Shipments.Sum(s => s.HandlingHours) == 0)
            throw new ArgumentException("Total handling hours must be greater than zero when terminal cost is positive.");
    }
}
