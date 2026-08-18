# DayCount.Net

Correct, zero-dependency ISDA day-count conventions for .NET. Year fractions and day counts under every standard convention, in `decimal`, with worked-example test vectors you can run yourself.

[![NuGet](https://img.shields.io/nuget/v/DayCount.Net.svg)](https://www.nuget.org/packages/DayCount.Net) &nbsp; MIT &nbsp; Zero dependencies &nbsp; Native AOT clean

## Why

Computing the year fraction between two dates is trivial until you meet the conventions real instruments use. The two ways teams do this today are both bad: pull in all of `QLNet` (a full QuantLib port) just to divide by 360, or hand-roll it and get the `30/360` end-of-month cases subtly wrong, silently mispricing accrued interest. `DayCount.Net` is the small, correct primitive in between.

## Install

```
dotnet add package DayCount.Net
```

## Use

```csharp
using DayCount;

var start = new DateOnly(2024, 1, 15);
var end   = new DateOnly(2024, 7, 15);

decimal yf = DayCounts.Actual360.YearFraction(start, end);
int days   = DayCounts.Actual360.DayCount(start, end);

// Resolve by name or alias (case- and space-insensitive)
decimal e = DayCounts.Parse("30E/360").YearFraction(start, end);
```

Actual/Actual ICMA is the one convention that needs the enclosing coupon period:

```csharp
var period = new CouponPeriod(new DateOnly(2024, 1, 15), new DateOnly(2024, 7, 15), Frequency: 2);
decimal yf = DayCounts.ActualActualIcma.YearFraction(start, end, period); // 0.5 for a regular semi-annual period
```

## The 30/360 gotcha this removes

The same two dates give three different day counts depending on the convention. From 28 Feb 2007 to 31 Aug 2007:

| Convention | Day count |
|---|---|
| 30/360 Bond Basis | 183 |
| 30E/360 (Eurobond) | 182 |
| 30E/360 ISDA (German) | 180 |

Most in-house code only knows one of these. The differences are in the D1/D2 end-of-month adjustments, and they are exactly where accrual bugs hide.

## Conventions

`ACT/360`, `ACT/365F`, `ACT/ACT ISDA`, `ACT/ACT ICMA`, `NL/365`, `30/360` (Bond Basis), `30E/360` (Eurobond), `30E/360 ISDA` (German), `1/1`. Each is a small class behind one `IDayCountConvention` interface; `DayCounts.All` enumerates them.

## Correctness

Every claim here is backed by the test suite, which you can run in five minutes:

- **ISDA worked-example vectors** for the three 30/360 variants (the table above and more), asserting exact day counts against the ISDA 2006 Section 4.16 rules.
- **Invariants** over every convention: antisymmetry (`f(a,b) == -f(b,a)`), equal dates are zero, exact day-count additivity for the actual conventions, and a full calendar year is exactly `1` under ACT/ACT ISDA (leap or not).
- **`decimal` throughout.** No binary floating-point drift in your accruals.

## Notes and limitations

- `decimal` output, `DateOnly` input only. Reversed dates return negative results by design.
- `30/360 Bond Basis` here is the ISDA 4.16(f) convention with no February end-of-month special case (that SIA/30U variant is a later addition).
- `30E/360 ISDA` models the common non-terminal accrual case; the maturity-date-in-February exception is not yet modelled.
- Calendar-only. Holidays and business days are the job of a separate library.

## License

MIT. Copyright Israel Iyonsi.
