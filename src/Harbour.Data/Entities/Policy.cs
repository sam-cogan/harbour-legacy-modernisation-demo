using System;

namespace Harbour.Data.Entities
{
    public class Policy
    {
        public int Id { get; set; }
        public int QuoteId { get; set; }
        public Quote Quote { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Premium { get; set; }
        public DateTime? CancelledOn { get; set; }
        public decimal? Refund { get; set; }
        public bool ClaimMade { get; set; }
    }
}
