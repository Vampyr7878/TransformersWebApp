using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System;
using TransformersWebApp.Data;
using System.Linq;
using System.Collections.Generic;

namespace TransformersWebApp.Areas.Checklists.Pages
{
    public class ToylineModel(AppDbContext db) : PageModel
    {
        private readonly AppDbContext db = db;

        public bool UserLogged { get; private set; }
        public Toyline Toyline { get; set; }
        public List<List<Checklist>> Checklist { get; set; }
        public List<Group> Groups { get; set; }

        public ActionResult OnGet(int? id)
        {
            UserLogged = Request.Cookies.TryGetValue("LoggedUser", out _);
            if (id != null)
            {
                Toyline = db.Toylines.FirstOrDefault(t => t.ID == id.Value);
                if (Toyline == null)
                {
                    return NotFound();
                }
                Groups = db.Groups.ToList();
                Checklist = db.Checklists.Where(c => c.Toyline == id.Value).GroupBy(c => c.Group).Select(group => group.OrderBy(c => c.ID)
                    .ToList()).ToList().OrderBy(c => c[0].ID).ToList();
                StringBuilder meta = new();
                meta.Append($"<meta property=\"og:title\" content=\"{Toyline.Name}\" />{Environment.NewLine}");
                meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
                meta.Append($"<meta property=\"og:image\" content=\"/images/Toylines/{Toyline.Image}\" />{Environment.NewLine}");
                ViewData["Metadata"] = meta.ToString();
                return Page();
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
