using Harbour.Domain.Pricing;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class PremiumCalculatorFactoryTests
    {
        [Test]
        public void Defaults_to_the_legacy_calculator_when_not_configured()
        {
            Assert.That(PremiumCalculatorFactory.Create(), Is.TypeOf<LegacyPremiumCalculator>());
        }
    }
}
