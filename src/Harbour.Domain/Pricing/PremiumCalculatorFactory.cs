using Harbour.Common;

namespace Harbour.Domain.Pricing
{
    public static class PremiumCalculatorFactory
    {
        // Setting "Harbour:PremiumCalculator": Legacy (default), Parallel, New
        public static IPremiumCalculator Create()
        {
            IPremiumCalculator calculator = AppConfig.Get("Harbour:PremiumCalculator", "Legacy") switch
            {
                "New" => new RatingTablePremiumCalculator(),
                "Parallel" => new ParallelRunPremiumCalculator(new LegacyPremiumCalculator(), new RatingTablePremiumCalculator()),
                _ => new LegacyPremiumCalculator()
            };
            Logger.Log("Premium calculator: " + calculator.GetType().Name);
            return calculator;
        }
    }
}
