using CostingSample;
using Xunit;

namespace CostingSample.Tests;

public sealed class CostAllocatorTests
{
    private readonly CostAllocator _allocator = new();

    [Fact]
    public void CategoryAllocationsReconcileExactly()
    {
        var output = _allocator.Allocate(Input());
        Assert.Equal(100m, output.Shipments.Sum(x => x.FuelCost));
        Assert.Equal(50m, output.Shipments.Sum(x => x.TerminalCost));
        Assert.Equal(10m, output.Shipments.Sum(x => x.AdministrativeCost));
    }

    [Fact]
    public void TotalsAndProfitAreInternallyConsistent()
    {
        var output = _allocator.Allocate(Input());
        Assert.All(output.Shipments, x =>
        {
            Assert.Equal(x.FuelCost + x.TerminalCost + x.AdministrativeCost, x.TotalAllocatedCost);
            Assert.Equal(x.Revenue - x.TotalAllocatedCost, x.Profit);
        });
        Assert.Equal(output.Shipments.Sum(x => x.TotalAllocatedCost), output.Totals.AllocatedCost);
    }

    [Fact]
    public void LargerDriversReceiveLargerAllocations()
    {
        var output = _allocator.Allocate(Input()).Shipments;
        Assert.True(output[1].FuelCost > output[0].FuelCost);
        Assert.True(output[1].TerminalCost > output[0].TerminalCost);
    }

    [Fact]
    public void ZeroRevenueProducesZeroMargin()
    {
        var input = Input() with { Shipments = new[] { Shipment("A", revenue: 0) } };
        Assert.Equal(0, _allocator.Allocate(input).Shipments.Single().ProfitMarginPercent);
    }

    [Fact]
    public void DuplicateIdsAreRejected()
    {
        var input = Input() with { Shipments = new[] { Shipment("A"), Shipment("A") } };
        Assert.Contains("unique", Assert.Throws<ArgumentException>(() => _allocator.Allocate(input)).Message);
    }

    [Fact]
    public void EmptyInputIsRejected()
    {
        var input = Input() with { Shipments = Array.Empty<Shipment>() };
        Assert.Throws<ArgumentException>(() => _allocator.Allocate(input));
    }

    [Fact]
    public void PositiveFuelRequiresTonMiles()
    {
        var input = Input() with { Shipments = new[] { Shipment("A") with { DistanceMiles = 0 } } };
        Assert.Contains("ton-miles", Assert.Throws<ArgumentException>(() => _allocator.Allocate(input)).Message);
    }

    [Fact]
    public void PositiveTerminalCostRequiresHandlingHours()
    {
        var input = Input() with { Shipments = new[] { Shipment("A") with { HandlingHours = 0 } } };
        Assert.Contains("handling hours", Assert.Throws<ArgumentException>(() => _allocator.Allocate(input)).Message);
    }

    [Fact]
    public void FractionalCentsReconcileDeterministically()
    {
        var shipments = new[] { Shipment("C"), Shipment("A"), Shipment("B") };
        var output = _allocator.Allocate(new(new(0, 0, 1), shipments));
        Assert.Equal(1m, output.Shipments.Sum(x => x.AdministrativeCost));
        Assert.Equal(0.34m, output.Shipments.Single(x => x.ShipmentId == "A").AdministrativeCost);
    }

    private static CostingInput Input() => new(new(100, 50, 10),
        new[] { Shipment("A"), Shipment("B", distance: 20, weight: 20, hours: 4) });

    private static Shipment Shipment(string id, decimal revenue = 500, decimal distance = 10,
        decimal weight = 10, decimal hours = 2) => new(id, $"Customer {id}", "Test", revenue, distance, weight, hours);
}
