using Harbour.Domain.Pricing;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class LegacyPremiumCalculatorTests : PremiumCalculatorContract
    {
        protected override IPremiumCalculator CreateCalculator() => new LegacyPremiumCalculator();
    }
}
