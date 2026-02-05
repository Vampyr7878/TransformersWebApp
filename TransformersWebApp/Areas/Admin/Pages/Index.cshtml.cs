using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TransformersWebApp.Areas.Admin.Pages
{
    public class IndexModel() : PageModel
    {
        public bool UserLogged { get; private set; }

        public ActionResult OnGet()
        {
            UserLogged = Request.Cookies.TryGetValue("LoggedUser", out _);
            if (UserLogged)
            {
                return Page();
            }
            return Unauthorized();
        }
    }
}
