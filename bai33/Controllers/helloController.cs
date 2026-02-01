using Microsoft.AspNetCore.Mvc;

namespace bai33.Controllers
{
    public class helloController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
