using System;
using Harbour.Common;
using Harbour.Data;
using Harbour.Data.Entities;

namespace Harbour.Domain
{
    public class PolicyService
    {
        private readonly QuoteRepository _repo = new QuoteRepository();
        private readonly RefundCalculator _refunds = new RefundCalculator();

        public Policy Bind(int quoteId)
        {
            var quote = _repo.Find(quoteId);
            if (quote == null) throw new InvalidOperationException("Quote not found");
            if (quote.Status != "Quoted") throw new InvalidOperationException("Quote cannot be bound");
            var start = Clock.Now().Date.AddDays(1);
            var policy = new Policy
            {
                QuoteId = quoteId,
                StartDate = start,
                EndDate = start.AddYears(1),
                Premium = quote.Premium
            };
            _repo.Save(policy);
            quote.Status = "Bound";
            _repo.Save(quote);
            Logger.Log("Bound policy " + policy.Id);
            return policy;
        }

        public decimal Cancel(int policyId)
        {
            var policy = _repo.FindPolicy(policyId);
            if (policy == null) throw new InvalidOperationException("Policy not found");
            var now = Clock.Now();
            policy.CancelledOn = now;
            policy.Refund = _refunds.Calculate(policy.Premium, policy.StartDate, policy.EndDate, now, policy.ClaimMade);
            _repo.Save(policy);
            return policy.Refund.Value;
        }
    }
}
