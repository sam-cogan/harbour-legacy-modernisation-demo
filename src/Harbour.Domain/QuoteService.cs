using System;
using Harbour.Common;
using Harbour.Data;
using Harbour.Data.Entities;
using Harbour.Domain.Models;
using Harbour.Domain.Pricing;

namespace Harbour.Domain
{
    public class QuoteService
    {
        private readonly QuoteRepository _repo = new QuoteRepository();
        private readonly IPremiumCalculator _calc;
        private readonly UnderwritingRules _rules = new UnderwritingRules();

        public QuoteService() : this(PremiumCalculatorFactory.Create())
        {
        }

        public QuoteService(IPremiumCalculator calculator)
        {
            Guard.NotNull(calculator, "calculator");
            _calc = calculator;
        }

        public QuoteResult CreateQuote(QuoteRequest request)
        {
            Guard.NotNull(request, "request");
            var decision = _rules.Evaluate(request);
            var result = new QuoteResult { Decision = decision };
            if (decision == UnderwritingDecision.Decline)
            {
                Logger.Log("Declined quote for " + request.Postcode);
                return result;
            }

            decimal premium = _calc.Calculate(request);
            decimal cap = decimal.Parse(AppConfig.Get("Harbour:MaxPremium", "5000"));
            if (premium > cap) premium = cap;

            string agent = RequestContext.CurrentUser ?? "system";

            var quote = new Quote
            {
                CreatedBy = agent,
                CreatedOn = Clock.Now(),
                DriverAge = request.DriverAge,
                Postcode = request.Postcode,
                VehicleGroup = request.VehicleGroup,
                AnnualMileage = request.AnnualMileage,
                VoluntaryExcess = request.VoluntaryExcess,
                NoClaimsYears = request.NoClaimsYears,
                ClaimsLast5Years = request.ClaimsLast5Years,
                ConvictionPoints = request.ConvictionPoints,
                PaymentFrequency = request.PaymentFrequency,
                Premium = premium,
                Status = decision == UnderwritingDecision.Refer ? "Referred" : "Quoted"
            };
            _repo.Save(quote);
            result.QuoteId = quote.Id;
            result.Premium = premium;
            Logger.Log("Quote " + quote.Id + " " + quote.Status + " " + premium);
            return result;
        }

        private decimal OldCalculate(QuoteRequest request)
        {
            decimal p = 300m + request.VehicleGroup * 12m;
            if (request.DriverAge < 25) p = p * 1.5m;
            return p;
        }
    }
}
