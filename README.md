# Activity Based Costing Sample

## Overview

This project models a simplified activity-based costing workflow that allocates shared railway operating costs to fictional shipments and calculates profitability. C# is the primary calculation engine; Python provides downstream reconciliation and analysis. The programs intentionally run separately through a shared JSON output file, resembling a batch-processing or financial-reporting workflow rather than an API integration.

## Problem Solved

This sample demonstrates how shared operating expenses can be allocated to individual shipments using measurable cost drivers. Fuel costs are allocated using ton-miles, terminal costs using handling hours, and administrative costs evenly. The resulting shipment-level profitability can support reporting and business decision-making.

## Design

```text
sample-data.json
        ↓
C# Costing Engine
        ↓
output.json
        ↓
Python Reconciliation and Reporting
```

The calculation engine separates JSON I/O from validated allocation logic. Its output includes shipment results and summary totals that the Python program independently recomputes.

## Validation

Validation includes C# unit tests, defensive input checks, exact cost reconciliation, Python independent verification, and shipment-level and summary-level checks. Invalid negative values, duplicate IDs, missing allocation bases, and empty inputs produce clear failures.

## Challenge and Tradeoff

Proportional financial allocations often produce fractional cents. Rounding every result independently can create a difference between the original shared-cost total and the final allocated total. The implementation preserves decimal precision, rounds only final allocations, and deterministically assigns any remaining difference to the shipment with the largest unrounded allocation. Shipment ID breaks ties. This adds some complexity but guarantees exact financial reconciliation.

The cost drivers are deliberately simplified for clarity. A production system could support additional drivers, but that complexity would require more source data, governance, and business validation.

## AI Tooling Disclosure

AI tooling was used as a development assistant throughout this sample project. Specifically, it was used to:

* Brainstorm project ideas and overall solution structure.
* Review and refactor portions of the implementation for readability and maintainability.
* Suggest clearer variable, method, and class names.
* Generate and refine unit test cases based on the implemented business logic.
* Draft and organize the C# project README documentation.
* Generate the companion Python reconciliation script used to validate the C# output.
* Review the code for potential edge cases and implementation improvements.

The overall project design, Activity-Based Costing approach, allocation methodology, calculations, validation strategy, and final code were reviewed, verified, and approved by the author. AI-generated suggestions were evaluated and modified where appropriate. No proprietary or confidential source code, business logic, or company intellectual property was used in creating this sample.


## Prerequisites

- .NET 10 SDK
- Python 3.10 or later

## Running the Project

Run each command from the repository root (`CostingSample`).

```bash
cd CSharp
dotnet run
```

```bash
cd CSharp.Tests
dotnet test
```

After the C# application generates `data/output.json`:

```bash
cd Python
python reconcile_costs.py
```

On Windows, `py reconcile_costs.py` may be used instead.

## Expected Workflow

```bash
cd CSharp
dotnet run

cd ../CSharp.Tests
dotnet test

cd ../Python
python reconcile_costs.py
```

## Code Sample Scope

The project is intentionally small and self-contained. It uses only fictional data and contains no proprietary employer code or business logic.
