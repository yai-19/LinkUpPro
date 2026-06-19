using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.App.Controllers
{
    public class BattleshipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
