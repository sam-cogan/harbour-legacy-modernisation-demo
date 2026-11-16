using System;
using Harbour.Common;
using Harbour.Data;
using Harbour.Data.Entities;
using Harbour.Domain.Refunds;

namespace Harbour.Domain
{
    public class PolicyService
    {
        private readonly QuoteRepository _repo = new QuoteRepository();
        private readonly IRefundCalculator _refunds;

        public PolicyService() : this(RefundCalculatorFactory.Create())
        {
        }

        public PolicyService(IRefundCalculator refunds)
        {
            Guard.NotNull(refunds, nameof(refunds));
            _refunds = refunds;
        }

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
            _repo.Archive(quote.Id, SnapshotSerializer.Serialize(new QuoteSnapshot
            {
                QuoteId = quote.Id,
                Postcode = quote.Postcode,
                DriverAge = quote.DriverAge,
                VehicleGroup = quote.VehicleGroup,
                Premium = quote.Premium,
                Status = quote.Status,
                TakenOn = Clock.Now()
            }), Clock.Now());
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
