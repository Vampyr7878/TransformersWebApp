using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.TechSpecs.Pages
{
    public class IndexModel(AppDbContext db) : PageModel
    {
        private readonly AppDbContext db = db;

        public List<Character> Characters { get; set; }
        public List<Faction> Factions { get; set; }

        public void OnGet()
        {
            Characters = db.Characters.ToList();
            Factions = db.Factions.ToList();
            StringBuilder meta = new();
            meta.Append($"<meta property=\"og:title\" content=\"Tech Specs\" />{Environment.NewLine}");
            meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
            ViewData["Metadata"] = meta.ToString();
        }
    }
}
