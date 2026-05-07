using Harbour.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Harbour.Web.Controllers
{
    public class QuoteController : Controller
    {
        public IActionResult Create()
        {
            return View(new QuoteRequest { PaymentFrequency = "Annual", VoluntaryExcess = 100 });
        }

        [HttpPost]
        public IActionResult Create(QuoteRequest model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = new Harbour.Domain.QuoteService().CreateQuote(model);
            ViewBag.Monthly = result.Premium.HasValue ? EstimateMonthly(result.Premium.Value) : 0m;
            return View("Result", result);
        }

        private decimal EstimateMonthly(decimal annual)
        {
            return System.Math.Round(annual * 1.125m / 12m, 2);
        }
    }
}
