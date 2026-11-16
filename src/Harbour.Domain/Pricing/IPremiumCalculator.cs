using Harbour.Domain.Models;

namespace Harbour.Domain.Pricing
{
    public interface IPremiumCalculator
    {
        decimal Calculate(QuoteRequest request);
    }
}
