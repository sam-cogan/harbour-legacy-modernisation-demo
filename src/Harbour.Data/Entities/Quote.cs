using System;
using System.ComponentModel.DataAnnotations;

namespace Harbour.Data.Entities
{
    public class Quote
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int DriverAge { get; set; }
        [MaxLength(10)]
        public string Postcode { get; set; }
        public int VehicleGroup { get; set; }
        public int AnnualMileage { get; set; }
        public int VoluntaryExcess { get; set; }
        public int NoClaimsYears { get; set; }
        public int ClaimsLast5Years { get; set; }
        public int ConvictionPoints { get; set; }
        [MaxLength(20)]
        public string PaymentFrequency { get; set; }
        public decimal Premium { get; set; }
        [MaxLength(20)]
        public string Status { get; set; }
    }
}
