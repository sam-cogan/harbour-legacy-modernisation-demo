using System;

namespace Harbour.Domain.Refunds
{
    // Implements BR-RF-01 to BR-RF-04 as explicit steps. Behaviour matches LegacyRefundCalculator.
    public sealed class DailyRateRefundCalculator : IRefundCalculator
    {
        private const int CoolingOffDays = 14;
        private const decimal AdminFee = 25m;

        public decimal Calculate(decimal premium, DateTime start, DateTime end, DateTime cancelOn, bool claimMade)
        {
            var effectiveCancel = cancelOn < start ? start : cancelOn;                   // BR-RF-01
            if (claimMade) return 0m;                                                     // BR-RF-02

            int daysUsed = (effectiveCancel - start).Days;
            if (daysUsed <= CoolingOffDays) return premium;                               // BR-RF-03

            int termDays = (end - start).Days;
            decimal unused = premium * (termDays - daysUsed) / termDays;                  // BR-RF-04
            return Math.Round(Math.Max(unused - AdminFee, 0m), 2);
        }
    }
}
