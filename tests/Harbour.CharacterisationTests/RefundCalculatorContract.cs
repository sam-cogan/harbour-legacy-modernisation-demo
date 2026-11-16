using System;
using System.Collections.Generic;
using Harbour.Domain.Refunds;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    public abstract class RefundCalculatorContract
    {
        protected abstract IRefundCalculator CreateRefundCalculator();

        private static TestCaseData Case(string name, decimal premium, DateTime start, DateTime end,
            DateTime cancelOn, bool claimMade, decimal expected)
        {
            return new TestCaseData(premium, start, end, cancelOn, claimMade, expected).SetName(name);
        }

        public static IEnumerable<TestCaseData> Cases()
        {
            return new[]
            {
            Case("Claim made means no refund", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 7, 1), true, 0.00m),
            Case("Day 14 is inside cooling-off", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 1, 15), false, 600.00m),
            Case("Day 15 is outside cooling-off", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 1, 16), false, 550.34m),
            Case("Mid-term cancellation", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 7, 2), false, 275.82m),
            Case("Cancellation near the end", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 12, 20), false, 0.00m),
            Case("Refund below admin fee is zero", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 12, 31), false, 0.00m),
            Case("Cancel date before start is cooling-off", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2025, 12, 1), false, 600.00m),
            Case("Same day cancellation is cooling-off", 600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 1, 1), false, 600.00m),
            };
        }

        [TestCaseSource(nameof(Cases))]
        public void Refund_matches_recorded_behaviour(decimal premium, DateTime start, DateTime end,
            DateTime cancelOn, bool claimMade, decimal expected)
        {
            var actual = CreateRefundCalculator().Calculate(premium, start, end, cancelOn, claimMade);
            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}
