using Microsoft.AspNetCore.Mvc;

namespace TransformersWebApp.Controllers
{
    public class AppController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("LoggedUser");
            return Redirect("~/");
        }
    }
}
