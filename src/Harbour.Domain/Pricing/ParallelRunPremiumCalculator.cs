using System;
using System.Threading;
using Harbour.Common;
using Harbour.Domain.Models;

namespace Harbour.Domain.Pricing
{
    // Runs both implementations, records differences, and always returns the primary result.
    public sealed class ParallelRunPremiumCalculator : IPremiumCalculator
    {
        private readonly IPremiumCalculator _primary;
        private readonly IPremiumCalculator _candidate;
        private int _mismatches;

        public ParallelRunPremiumCalculator(IPremiumCalculator primary, IPremiumCalculator candidate)
        {
            Guard.NotNull(primary, nameof(primary));
            Guard.NotNull(candidate, nameof(candidate));
            _primary = primary;
            _candidate = candidate;
        }

        public int Mismatches => _mismatches;

        public decimal Calculate(QuoteRequest request)
        {
            decimal expected = _primary.Calculate(request);
            try
            {
                decimal actual = _candidate.Calculate(request);
                if (actual != expected)
                {
                    Interlocked.Increment(ref _mismatches);
                    Logger.Log($"Premium mismatch: primary {expected:0.00}, candidate {actual:0.00}");
                }
                else
                {
                    Logger.Log($"Premium match: primary {expected:0.00}, candidate {actual:0.00}");
                }
            }
            catch (Exception ex)
            {
                Interlocked.Increment(ref _mismatches);
                Logger.Log("Premium candidate failed: " + ex.Message);
            }
            return expected;
        }
    }
}
