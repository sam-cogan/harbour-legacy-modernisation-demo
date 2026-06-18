using Harbour.Common;
using Harbour.Domain.Models;

namespace Harbour.Domain
{
    public class UnderwritingRules
    {
        public UnderwritingDecision Evaluate(QuoteRequest q)
        {
            if (q.DriverAge < 17 || q.DriverAge > 85) return UnderwritingDecision.Decline;
            if (q.VehicleGroup > 45) return UnderwritingDecision.Decline;
            if (q.ConvictionPoints >= 12) return UnderwritingDecision.Decline;
            if (q.ClaimsLast5Years > 3) return UnderwritingDecision.Decline;
            if (q.ConvictionPoints >= 9 || q.ClaimsLast5Years == 3) return UnderwritingDecision.Refer;
            if (q.DriverAge < 21 && q.VehicleGroup > 30) return UnderwritingDecision.Refer;
            if (PostcodeHelper.Area(q.Postcode) == "") return UnderwritingDecision.Refer;
            return UnderwritingDecision.Accept;
        }
    }
}
