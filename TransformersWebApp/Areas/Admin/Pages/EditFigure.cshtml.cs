using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.Admin.Pages
{
    public class EditFigureModel(AppDbContext db) : PageModel
    {
        private readonly AppDbContext db = db;

        public bool UserLogged { get; private set; }
        public List<Faction> Factions { get; private set; }
        public List<Toyline> Toylines { get; private set; }
        public List<Figure> Figures { get; private set; }

        public ActionResult OnGet()
        {
            UserLogged = Request.Cookies.TryGetValue("LoggedUser", out _);
            if (!UserLogged)
            {
                return Unauthorized();
            }
            Factions = db.Factions.ToList();
            Toylines = db.Toylines.ToList();
            Figures = db.Figures.ToList();
            return Page();
        }
    }
}
