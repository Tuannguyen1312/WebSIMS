using Microsoft.AspNetCore.Mvc;

namespace WebSMS.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
