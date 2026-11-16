using Harbour.Domain.Refunds;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class DailyRateRefundCalculatorTests : RefundCalculatorContract
    {
        protected override IRefundCalculator CreateRefundCalculator() => new DailyRateRefundCalculator();
    }
}
