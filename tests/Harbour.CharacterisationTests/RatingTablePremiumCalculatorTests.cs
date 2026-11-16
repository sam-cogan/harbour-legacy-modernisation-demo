using Harbour.Domain.Pricing;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class RatingTablePremiumCalculatorTests : PremiumCalculatorContract
    {
        protected override IPremiumCalculator CreateCalculator() => new RatingTablePremiumCalculator();
    }
}
