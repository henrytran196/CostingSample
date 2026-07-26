#!/usr/bin/env python3
import json
import sys
from collections import defaultdict
from decimal import Decimal
from pathlib import Path
from typing import Any

CENT = Decimal("0.01")


def load_output() -> dict[str, Any]:
    path = Path(__file__).resolve().parent.parent / "data" / "output.json"
    with path.open(encoding="utf-8") as file:
        return json.load(file, parse_float=Decimal, parse_int=Decimal)


def money(value: Decimal) -> str:
    return f"${value:,.2f}"


def reconcile(data: dict[str, Any]) -> list[str]:
    rows, shared, totals = data["shipments"], data["sharedCosts"], data["totals"]
    checks = [
        ("Fuel allocations", sum(r["fuelCost"] for r in rows), shared["fuelCost"]),
        ("Terminal allocations", sum(r["terminalCost"] for r in rows), shared["terminalCost"]),
        ("Administrative allocations", sum(r["administrativeCost"] for r in rows), shared["administrativeCost"]),
        ("Revenue totals", sum(r["revenue"] for r in rows), totals["revenue"]),
        ("Profit totals", sum(r["profit"] for r in rows), totals["profit"]),
    ]
    errors = [f"{name}: calculated {money(actual)}, reported {money(expected)}"
              for name, actual, expected in checks if actual != expected]
    for row in rows:
        expected = row["revenue"] - row["totalAllocatedCost"]
        if row["profit"] != expected:
            errors.append(f"{row['shipmentId']}: profit {money(row['profit'])} should be {money(expected)}")
    return errors


def summarize_by_segment(rows: list[dict[str, Any]]) -> list[tuple[str, dict[str, Decimal]]]:
    summary: dict[str, dict[str, Decimal]] = defaultdict(
        lambda: {"count": Decimal(0), "revenue": Decimal(0), "cost": Decimal(0), "profit": Decimal(0)})
    for row in rows:
        item = summary[row["segment"]]
        item["count"] += 1
        item["revenue"] += row["revenue"]
        item["cost"] += row["totalAllocatedCost"]
        item["profit"] += row["profit"]
    return sorted(summary.items(), key=lambda item: (-item[1]["profit"], item[0]))


def print_report(data: dict[str, Any]) -> bool:
    errors = reconcile(data)
    print("Cost Reconciliation Report\n--------------------------")
    if errors:
        for error in errors:
            print(f"FAIL: {error}")
        return False
    shared = data["sharedCosts"]
    print(f"PASS: Fuel allocations reconcile to {money(shared['fuelCost'])}")
    print(f"PASS: Terminal allocations reconcile to {money(shared['terminalCost'])}")
    print(f"PASS: Administrative allocations reconcile to {money(shared['administrativeCost'])}")
    print("PASS: Revenue totals reconcile\nPASS: Profit totals reconcile")
    print("PASS: Shipment-level profit calculations are valid")
    print("\nProfitability by Marketing Segment\n----------------------------------")
    for segment, item in summarize_by_segment(data["shipments"]):
        margin = Decimal(0) if item["revenue"] == 0 else item["profit"] / item["revenue"] * 100
        print(f"{segment}\n  Shipments: {item['count']:.0f}\n  Revenue: {money(item['revenue'])}")
        print(f"  Allocated cost: {money(item['cost'])}\n  Profit: {money(item['profit'])}\n  Margin: {margin:.2f}%\n")
    print("Lowest-Margin Shipments\n-----------------------")
    for row in sorted(data["shipments"], key=lambda r: (r["profitMarginPercent"], r["shipmentId"]))[:3]:
        print(f"{row['shipmentId']} | {row['segment']} | {row['profitMarginPercent']:.2f}%")
    print("\nReconciliation completed successfully.")
    return True


def main() -> int:
    try:
        return 0 if print_report(load_output()) else 1
    except (OSError, KeyError, ValueError, json.JSONDecodeError) as error:
        print(f"Reconciliation failed: {error}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
