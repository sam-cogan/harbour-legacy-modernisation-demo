using System;
using Harbour.Common;
using Harbour.Domain.Models;

namespace Harbour.Domain.Pricing
{
    public class LegacyPremiumCalculator : IPremiumCalculator
    {
        static string[] london = new string[] { "E", "N", "NW", "SE", "SW", "W", "EC", "WC" };

        public decimal Calculate(QuoteRequest q)
        {
            Guard.NotNull(q, "q");
            decimal b = 280m + q.VehicleGroup * 14.5m;
            decimal r = 1.0m;

            if (q.DriverAge < 25) r = 1.35m;
            else if (q.DriverAge < 30) r = 1.15m;
            else if (q.DriverAge >= 75) r = 1.4m;
            else if (q.DriverAge >= 70) r = 1.2m;

            string area = PostcodeHelper.Area(q.Postcode);
            if (area == "BT") r = r * 0.92m;
            else if (area == "G" || area == "L") r = r * 1.18m;
            else if (area == "M") r = r * 1.12m;
            else if (Array.IndexOf(london, area) >= 0) r = r * 1.25m;

            if (q.ClaimsLast5Years > 2) r = r * 1.2m;
            else if (q.ClaimsLast5Years > 0) r = r * 1.1m;

            if (q.ConvictionPoints >= 6) r = r * 1.3m;
            else if (q.ConvictionPoints >= 3) r = r * 1.1m;

            decimal d = 0m;
            switch (q.NoClaimsYears)
            {
                case 0: d = 0m; break;
                case 1: d = 0.1m; break;
                case 2: d = 0.2m; break;
                case 3: d = 0.3m; break;
                case 4: d = 0.35m; break;
                default: d = 0.45m; break;
            }
            r = r * (1m - d);

            if (q.AnnualMileage > 12000) r = r * (1m + (q.AnnualMileage - 12000) / 100000m);

            if (q.VoluntaryExcess >= 500) r = r * 0.9m;
            else if (q.VoluntaryExcess >= 250) r = r * 0.95m;
            else if (q.VoluntaryExcess >= 100) r = r * 0.98m;

            decimal p = b * r;
            if (q.PaymentFrequency == "Monthly") p = p * 1.125m;
            if (p < 250m) p = 250m;
            return Math.Round(p, 2);
        }
    }
}
