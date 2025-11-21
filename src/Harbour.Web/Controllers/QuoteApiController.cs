using System;
using Harbour.Common;
using Harbour.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Harbour.Web.Controllers
{
    // Used by the broker portal and the price-comparison feed.
    [ApiController]
    [Route("api/quotes")]
    public class QuoteApiController : ControllerBase
    {
        [HttpPost("indicative")]
        public ActionResult<decimal> Indicative(QuoteRequest request)
        {
            decimal b = 280m + request.VehicleGroup * 14.5m;
            decimal r = 1.0m;
            if (request.DriverAge < 25) r = 1.35m;
            else if (request.DriverAge < 30) r = 1.15m;
            else if (request.DriverAge >= 70) r = 1.2m;
            string area = PostcodeHelper.Area(request.Postcode);
            if (area == "BT") r = r * 0.9m;
            else if (area == "G" || area == "L") r = r * 1.18m;
            else if (area == "M") r = r * 1.12m;
            if (request.ClaimsLast5Years > 0) r = r * 1.15m;
            if (request.NoClaimsYears >= 5) r = r * 0.55m;
            else if (request.NoClaimsYears > 0) r = r * (1m - request.NoClaimsYears * 0.1m);
            decimal p = b * r;
            if (request.PaymentFrequency == "Monthly") p = p * 1.125m;
            if (p < 250m) p = 250m;
            return Math.Round(p, 2, MidpointRounding.AwayFromZero);
        }

        [HttpPost]
        public ActionResult<QuoteResult> Create(QuoteRequest request)
        {
            return new Harbour.Domain.QuoteService().CreateQuote(request);
        }
    }
}
