using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;
using TransformersWebApp.Data;
using TransformersWebApp.Util;

namespace TransformersWebApp.Areas.Login.Pages
{
    public class IndexModel(AppDbContext db) : PageModel
    {
        private readonly AppDbContext db = db;

        public bool UserLogged { get; private set; }

        public ActionResult OnGet()
        {
            return Page();
        }

        public ActionResult OnPost(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                UserLogged = Request.Cookies.TryGetValue("LoggedUser", out _);
                if (UserLogged)
                {
                    return Redirect("~/");
                }
                return Page();
            }
            var user = db.Users.FirstOrDefault(u => u.Login == login);
            if (user == null)
            {
                return Page();
            }
            if (UserSrv.VeriftyPassword(login, password, user.Password, user.Salt))
            {
                var cookie = new CookieOptions
                {
                    Expires = DateTime.UtcNow.AddHours(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };
                Response.Cookies.Append("LoggedUser", login, cookie);
                return Redirect("~/");
            }
            return Page();
        }
    }
}
