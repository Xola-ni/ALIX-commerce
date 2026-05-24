using Microsoft.AspNetCore.Mvc;

namespace KasiPay.Controllers
{
    public class SalesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
