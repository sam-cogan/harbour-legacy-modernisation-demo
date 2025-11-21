using System;

namespace Harbour.Data.Entities
{
    public class ArchivedQuote
    {
        public int Id { get; set; }
        public int QuoteId { get; set; }
        public DateTime ArchivedOn { get; set; }
        public byte[] Payload { get; set; }
    }
}
