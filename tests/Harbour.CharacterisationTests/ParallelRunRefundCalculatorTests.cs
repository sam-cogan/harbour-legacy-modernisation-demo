using System;
using System.Collections.Generic;
using Harbour.Domain.Refunds;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class ParallelRunRefundCalculatorTests
    {
        private sealed class FixedRefund : IRefundCalculator
        {
            private readonly decimal _value;
            public FixedRefund(decimal value) => _value = value;
            public decimal Calculate(decimal premium, DateTime start, DateTime end, DateTime cancelOn, bool claimMade) => _value;
        }

        public static IEnumerable<TestCaseData> Cases() => RefundCalculatorContract.Cases();

        [TestCaseSource(nameof(Cases))]
        public void Legacy_and_new_agree_on_every_recorded_case(decimal premium, DateTime start, DateTime end,
            DateTime cancelOn, bool claimMade, decimal expected)
        {
            var parallel = new ParallelRunRefundCalculator(new LegacyRefundCalculator(), new DailyRateRefundCalculator());

            var actual = parallel.Calculate(premium, start, end, cancelOn, claimMade);

            Assert.That(actual, Is.EqualTo(expected));
            Assert.That(parallel.Mismatches, Is.EqualTo(0));
        }

        [Test]
        public void Mismatch_is_counted_and_primary_result_is_returned()
        {
            var parallel = new ParallelRunRefundCalculator(new FixedRefund(100m), new FixedRefund(99m));

            var actual = parallel.Calculate(600m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), new DateTime(2026, 6, 1), false);

            Assert.That(actual, Is.EqualTo(100m));
            Assert.That(parallel.Mismatches, Is.EqualTo(1));
        }

        [Test]
        public void Factory_defaults_to_the_legacy_calculator()
        {
            Assert.That(RefundCalculatorFactory.Create(), Is.TypeOf<LegacyRefundCalculator>());
        }
    }
}
