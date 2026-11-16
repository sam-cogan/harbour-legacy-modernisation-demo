using System.Collections.Generic;
using Harbour.Domain.Pricing;
using Harbour.Domain.Models;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    public abstract class PremiumCalculatorContract
    {
        protected abstract IPremiumCalculator CreateCalculator();

        private static TestCaseData Case(string name, int age, string postcode, int group, int miles,
            int excess, int ncd, int claims, int points, string frequency, decimal expected)
        {
            var request = new QuoteRequest
            {
                DriverAge = age,
                Postcode = postcode,
                VehicleGroup = group,
                AnnualMileage = miles,
                VoluntaryExcess = excess,
                NoClaimsYears = ncd,
                ClaimsLast5Years = claims,
                ConvictionPoints = points,
                PaymentFrequency = frequency
            };
            return new TestCaseData(request, expected).SetName(name);
        }

        public static IEnumerable<TestCaseData> Cases()
        {
            return new[]
            {
            Case("Mid-age rural baseline", 40, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 425.00m),
            Case("Age 24 is young driver", 24, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 573.75m),
            Case("Age 25 leaves young band", 25, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 488.75m),
            Case("Age 29 still 25-29 band", 29, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 488.75m),
            Case("Age 30 leaves 25-29 band", 30, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 425.00m),
            Case("Age 69 no loading", 69, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 425.00m),
            Case("Age 70 loading starts", 70, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 510.00m),
            Case("Age 74 still 70-74 band", 74, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 510.00m),
            Case("Age 75 higher loading", 75, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 595.00m),
            Case("Belfast postcode BT discount", 40, "BT1 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 391.00m),
            Case("Glasgow G loading", 40, "G1 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 501.50m),
            Case("Liverpool L loading", 40, "L1 8JQ", 10, 8000, 0, 0, 0, 0, "Annual", 501.50m),
            Case("Manchester M loading", 40, "M1 1AE", 10, 8000, 0, 0, 0, 0, "Annual", 476.00m),
            Case("London SW loading", 40, "SW1A 1AA", 10, 8000, 0, 0, 0, 0, "Annual", 531.25m),
            Case("London EC loading", 40, "EC1A 1BB", 10, 8000, 0, 0, 0, 0, "Annual", 531.25m),
            Case("Postcode is trimmed and case-insensitive", 40, " bt1 1aa ", 10, 8000, 0, 0, 0, 0, "Annual", 391.00m),
            Case("One claim", 40, "CF10 1AA", 10, 8000, 0, 0, 1, 0, "Annual", 467.50m),
            Case("Two claims", 40, "CF10 1AA", 10, 8000, 0, 0, 2, 0, "Annual", 467.50m),
            Case("Three claims", 40, "CF10 1AA", 10, 8000, 0, 0, 3, 0, "Annual", 510.00m),
            Case("Three conviction points", 40, "CF10 1AA", 10, 8000, 0, 0, 0, 3, "Annual", 467.50m),
            Case("Six conviction points", 40, "CF10 1AA", 10, 8000, 0, 0, 0, 6, "Annual", 552.50m),
            Case("NCD 1 year", 40, "CF10 1AA", 10, 8000, 0, 1, 0, 0, "Annual", 382.50m),
            Case("NCD 4 years", 40, "CF10 1AA", 30, 8000, 0, 4, 0, 0, "Annual", 464.75m),
            Case("NCD 5 years", 40, "CF10 1AA", 30, 8000, 0, 5, 0, 0, "Annual", 393.25m),
            Case("NCD 9 years capped at 5-year discount", 40, "CF10 1AA", 30, 8000, 0, 9, 0, 0, "Annual", 393.25m),
            Case("NCD still applies with a claim", 40, "CF10 1AA", 30, 8000, 0, 5, 2, 0, "Annual", 432.58m),
            Case("Mileage 12000 has no loading", 40, "CF10 1AA", 10, 12000, 0, 0, 0, 0, "Annual", 425.00m),
            Case("Mileage 12001 loading starts", 40, "CF10 1AA", 10, 12001, 0, 0, 0, 0, "Annual", 425.00m),
            Case("Mileage 20000", 40, "CF10 1AA", 10, 20000, 0, 0, 0, 0, "Annual", 459.00m),
            Case("Voluntary excess 100", 40, "CF10 1AA", 10, 8000, 100, 0, 0, 0, "Annual", 416.50m),
            Case("Voluntary excess 250", 40, "CF10 1AA", 10, 8000, 250, 0, 0, 0, "Annual", 403.75m),
            Case("Voluntary excess 500", 40, "CF10 1AA", 10, 8000, 500, 0, 0, 0, "Annual", 382.50m),
            Case("Voluntary excess 99 gets no discount", 40, "CF10 1AA", 10, 8000, 99, 0, 0, 0, "Annual", 425.00m),
            Case("Monthly payment loading", 40, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Monthly", 478.12m),
            Case("Unknown payment frequency treated as annual", 40, "CF10 1AA", 10, 8000, 0, 0, 0, 0, "Weekly", 425.00m),
            Case("Minimum premium floor", 40, "CF10 1AA", 1, 8000, 500, 5, 0, 0, "Annual", 250.00m),
            Case("Rounding midpoint goes to even", 22, "CF10 1AA", 3, 8000, 0, 0, 0, 0, "Annual", 436.72m),
            Case("High risk combination", 22, "M1 1AE", 40, 18000, 0, 0, 2, 6, "Monthly", 2217.40m),
            Case("Missing postcode gets no area loading", 40, "", 10, 8000, 0, 0, 0, 0, "Annual", 425.00m),
            };
        }

        [TestCaseSource(nameof(Cases))]
        public void Premium_matches_recorded_behaviour(QuoteRequest request, decimal expected)
        {
            var actual = CreateCalculator().Calculate(request);
            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}
