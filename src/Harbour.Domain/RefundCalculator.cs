using System;

namespace Harbour.Domain
{
    public class RefundCalculator
    {
        public decimal Calculate(decimal premium, DateTime start, DateTime end, DateTime cancelOn, bool claimMade)
        {
            if (cancelOn < start) cancelOn = start;
            int totalDays = (end - start).Days;
            int used = (cancelOn - start).Days;
            if (claimMade) return 0m;
            if (used <= 14) return premium;
            decimal refund = premium * (totalDays - used) / totalDays;
            refund = refund - 25m;
            if (refund < 0m) refund = 0m;
            return Math.Round(refund, 2);
        }
    }
}
