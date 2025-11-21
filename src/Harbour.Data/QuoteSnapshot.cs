using System;

namespace Harbour.Data
{
    [Serializable]
    public class QuoteSnapshot
    {
        public int QuoteId { get; set; }
        public string Postcode { get; set; }
        public int DriverAge { get; set; }
        public int VehicleGroup { get; set; }
        public decimal Premium { get; set; }
        public string Status { get; set; }
        public DateTime TakenOn { get; set; }
    }
}
