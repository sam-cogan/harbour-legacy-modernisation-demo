using System;

namespace Harbour.Domain.Refunds
{
    public interface IRefundCalculator
    {
        decimal Calculate(decimal premium, DateTime start, DateTime end, DateTime cancelOn, bool claimMade);
    }
}
