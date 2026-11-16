using System.Collections.Generic;
using Harbour.Domain.Models;
using Harbour.Domain.Pricing;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class ParallelRunPremiumCalculatorTests
    {
        private sealed class FixedPremium : IPremiumCalculator
        {
            private readonly decimal _value;
            public FixedPremium(decimal value) => _value = value;
            public decimal Calculate(QuoteRequest request) => _value;
        }

        public static IEnumerable<TestCaseData> Cases() => PremiumCalculatorContract.Cases();

        [TestCaseSource(nameof(Cases))]
        public void Legacy_and_new_agree_on_every_recorded_case(QuoteRequest request, decimal expected)
        {
            var parallel = new ParallelRunPremiumCalculator(new LegacyPremiumCalculator(), new RatingTablePremiumCalculator());

            var actual = parallel.Calculate(request);

            Assert.That(actual, Is.EqualTo(expected));
            Assert.That(parallel.Mismatches, Is.EqualTo(0));
        }

        [Test]
        public void Mismatch_is_counted_and_primary_result_is_returned()
        {
            var parallel = new ParallelRunPremiumCalculator(new FixedPremium(300m), new FixedPremium(301m));

            var actual = parallel.Calculate(new QuoteRequest());

            Assert.That(actual, Is.EqualTo(300m));
            Assert.That(parallel.Mismatches, Is.EqualTo(1));
        }
    }
}
