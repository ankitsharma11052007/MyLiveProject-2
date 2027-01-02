using Microsoft.AspNetCore.Mvc;

namespace MyLiveProject_2.Controllers
{
    public class FirstController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Error()
        {
            return View();
        }
                public IActionResult mobile_number()
        {
            return View();
        }
    }
}
