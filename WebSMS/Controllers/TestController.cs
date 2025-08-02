using Microsoft.AspNetCore.Mvc;

namespace WebSMS.Controllers
{
    public class TestController : Controller
    {
        public string About( int id , string name)
        {

            return "Test web - demo : ID =" + id + " ,Name = " + name;

            // tren URL , test = ten cua controller
            // about = method of controller test 
            //?id -&name : tham so tren URL

        }
        public IActionResult Index() 
        {
            return View();
            // lam viec voi thu muc View 
            // trong thu muc View tao mot thu muc trung voi ten controller
            // trong thu muc trung voi ten controller , tao mot file trung voi ten ham trong controller
            
        }


    }
}
