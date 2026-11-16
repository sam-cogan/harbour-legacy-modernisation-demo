using Harbour.Common;

namespace Harbour.Domain.Refunds
{
    public static class RefundCalculatorFactory
    {
        // Setting "Harbour:RefundCalculator": Legacy (default), Parallel, New
        public static IRefundCalculator Create() => AppConfig.Get("Harbour:RefundCalculator", "Legacy") switch
        {
            "New" => new DailyRateRefundCalculator(),
            "Parallel" => new ParallelRunRefundCalculator(new LegacyRefundCalculator(), new DailyRateRefundCalculator()),
            _ => new LegacyRefundCalculator()
        };
    }
}
