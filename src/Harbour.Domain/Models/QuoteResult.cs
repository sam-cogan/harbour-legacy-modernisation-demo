namespace Harbour.Domain.Models
{
    public enum UnderwritingDecision
    {
        Accept = 0,
        Refer = 1,
        Decline = 2
    }

    public class QuoteResult
    {
        public int QuoteId { get; set; }
        public UnderwritingDecision Decision { get; set; }
        public decimal? Premium { get; set; }
    }
}
