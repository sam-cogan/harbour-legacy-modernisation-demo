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
            return View("Result", result);
        }
    }
}
