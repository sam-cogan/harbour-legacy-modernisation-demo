using Harbour.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Harbour.Web.Controllers
{
    public class PolicyController : Controller
    {
        [HttpPost]
        public IActionResult Bind(int quoteId)
        {
            var policy = new PolicyService().Bind(quoteId);
            return View(policy);
        }

        [HttpPost]
        public IActionResult Cancel(int policyId)
        {
            decimal refund = new PolicyService().Cancel(policyId);
            ViewBag.Refund = refund;
            return View();
        }
    }
}
