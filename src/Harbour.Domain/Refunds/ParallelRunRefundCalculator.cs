using System;
using System.Threading;
using Harbour.Common;

namespace Harbour.Domain.Refunds
{
    // Runs both implementations, records differences, and always returns the primary result.
    public sealed class ParallelRunRefundCalculator : IRefundCalculator
    {
        private readonly IRefundCalculator _primary;
        private readonly IRefundCalculator _candidate;
        private int _mismatches;

        public ParallelRunRefundCalculator(IRefundCalculator primary, IRefundCalculator candidate)
        {
            Guard.NotNull(primary, nameof(primary));
            Guard.NotNull(candidate, nameof(candidate));
            _primary = primary;
            _candidate = candidate;
        }

        public int Mismatches => _mismatches;

        public decimal Calculate(decimal premium, DateTime start, DateTime end, DateTime cancelOn, bool claimMade)
        {
            decimal expected = _primary.Calculate(premium, start, end, cancelOn, claimMade);
            try
            {
                decimal actual = _candidate.Calculate(premium, start, end, cancelOn, claimMade);
                if (actual != expected)
                {
                    Interlocked.Increment(ref _mismatches);
                    Logger.Log($"Refund mismatch: primary {expected}, candidate {actual}");
                }
            }
            catch (Exception ex)
            {
                Interlocked.Increment(ref _mismatches);
                Logger.Log("Refund candidate failed: " + ex.Message);
            }
            return expected;
        }
    }
}
