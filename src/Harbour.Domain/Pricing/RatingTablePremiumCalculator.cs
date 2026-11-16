using System;
using System.Collections.Generic;
using Harbour.Common;
using Harbour.Domain.Models;

namespace Harbour.Domain.Pricing
{
    // Table-driven implementation of the same rules as LegacyPremiumCalculator (BR-PR-01 to BR-PR-11).
    // Behaviour is intentionally identical, including banker's rounding and the unknown-frequency fallback.
    public sealed class RatingTablePremiumCalculator : IPremiumCalculator
    {
        private const decimal BasePremium = 280m;
        private const decimal PerVehicleGroup = 14.5m;
        private const decimal MonthlyLoading = 1.125m;
        private const decimal MinimumPremium = 250m;
        private const int MileageThreshold = 12000;

        private static readonly Dictionary<string, decimal> AreaFactors = new()
        {
            ["BT"] = 0.92m,
            ["G"] = 1.18m, ["L"] = 1.18m,
            ["M"] = 1.12m,
            ["E"] = 1.25m, ["N"] = 1.25m, ["NW"] = 1.25m, ["SE"] = 1.25m,
            ["SW"] = 1.25m, ["W"] = 1.25m, ["EC"] = 1.25m, ["WC"] = 1.25m
        };

        private static readonly (int Minimum, decimal Factor)[] ClaimsSteps = { (3, 1.2m), (1, 1.1m) };
        private static readonly (int Minimum, decimal Factor)[] ConvictionSteps = { (6, 1.3m), (3, 1.1m) };
        private static readonly (int Minimum, decimal Factor)[] ExcessSteps = { (500, 0.9m), (250, 0.95m), (100, 0.98m) };
        private static readonly decimal[] NoClaimsDiscounts = { 0m, 0.1m, 0.2m, 0.3m, 0.35m };
        private const decimal MaxNoClaimsDiscount = 0.45m;

        public decimal Calculate(QuoteRequest request)
        {
            Guard.NotNull(request, nameof(request));

            decimal rate = 1m;
            rate *= AgeFactor(request.DriverAge);
            rate *= AreaFactors.TryGetValue(PostcodeHelper.Area(request.Postcode), out var area) ? area : 1m;
            rate *= StepFactor(ClaimsSteps, request.ClaimsLast5Years);
            rate *= StepFactor(ConvictionSteps, request.ConvictionPoints);
            rate *= 1m - NoClaimsDiscount(request.NoClaimsYears);
            rate *= request.AnnualMileage > MileageThreshold ? 1m + (request.AnnualMileage - MileageThreshold) / 100000m : 1m;
            rate *= StepFactor(ExcessSteps, request.VoluntaryExcess);

            decimal premium = (BasePremium + request.VehicleGroup * PerVehicleGroup) * rate;
            if (request.PaymentFrequency == "Monthly") premium *= MonthlyLoading;
            if (premium < MinimumPremium) premium = MinimumPremium;
            return Math.Round(premium, 2);
        }

        private static decimal AgeFactor(int age) => age switch
        {
            < 25 => 1.35m,
            < 30 => 1.15m,
            >= 75 => 1.4m,
            >= 70 => 1.2m,
            _ => 1m
        };

        private static decimal StepFactor((int Minimum, decimal Factor)[] steps, int value)
        {
            foreach (var step in steps)
            {
                if (value >= step.Minimum) return step.Factor;
            }
            return 1m;
        }

        private static decimal NoClaimsDiscount(int years) =>
            years >= 0 && years < NoClaimsDiscounts.Length ? NoClaimsDiscounts[years] : MaxNoClaimsDiscount;
    }
}
