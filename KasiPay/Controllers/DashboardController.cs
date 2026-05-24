using Microsoft.AspNetCore.Mvc;

namespace KasiPay.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
