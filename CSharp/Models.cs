namespace CostingSample;

public sealed record Shipment(string ShipmentId, string Customer, string Segment, decimal Revenue,
    decimal DistanceMiles, decimal WeightTons, decimal HandlingHours);
public sealed record SharedCosts(decimal FuelCost, decimal TerminalCost, decimal AdministrativeCost);
public sealed record CostingInput(SharedCosts SharedCosts, IReadOnlyList<Shipment> Shipments);
public sealed record ShipmentProfitability(string ShipmentId, string Customer, string Segment,
    decimal Revenue, decimal TonMiles, decimal FuelCost, decimal TerminalCost,
    decimal AdministrativeCost, decimal TotalAllocatedCost, decimal Profit, decimal ProfitMarginPercent);
public sealed record CostingTotals(decimal Revenue, decimal AllocatedFuelCost, decimal AllocatedTerminalCost,
    decimal AllocatedAdministrativeCost, decimal AllocatedCost, decimal Profit);
public sealed record CostingOutput(SharedCosts SharedCosts, IReadOnlyList<ShipmentProfitability> Shipments,
    CostingTotals Totals);
