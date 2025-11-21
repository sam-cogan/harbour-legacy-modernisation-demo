namespace Harbour.Domain.Models
{
    public class QuoteRequest
    {
        public int DriverAge { get; set; }
        public string Postcode { get; set; }
        public int VehicleGroup { get; set; }
        public int AnnualMileage { get; set; }
        public int VoluntaryExcess { get; set; }
        public int NoClaimsYears { get; set; }
        public int ClaimsLast5Years { get; set; }
        public int ConvictionPoints { get; set; }
        public string PaymentFrequency { get; set; }
    }
}
