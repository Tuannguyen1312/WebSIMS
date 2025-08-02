using Microsoft.AspNetCore.Mvc;

namespace WebSMS.Controllers
{
    public class DemoController : Controller
    {
        public string  Index()
        {

            return "Hello Word , ASP NET CORE MVC";
            //   return View();
            // cac chay: link tren trinh duyet
            // https://localhost:7278/

        }
    }
}
