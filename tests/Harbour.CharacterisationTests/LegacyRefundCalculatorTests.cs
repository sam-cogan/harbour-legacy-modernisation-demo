using Harbour.Domain.Refunds;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class LegacyRefundCalculatorTests : RefundCalculatorContract
    {
        protected override IRefundCalculator CreateRefundCalculator() => new LegacyRefundCalculator();
    }
}
