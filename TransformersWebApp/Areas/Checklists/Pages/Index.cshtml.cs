using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.Checklists.Pages
{
    public class IndexModel(AppDbContext db) : PageModel
    {
        private readonly AppDbContext db = db;

        public List<Toyline> Toylines { get; set; }

        public void OnGet()
        {
            Toylines = db.Toylines.Join(db.Checklists, t => t.ID, c => c.Toyline, (t, c) => t).Distinct().ToList();
            StringBuilder meta = new();
            meta.Append($"<meta property=\"og:title\" content=\"Tech Specs\" />{Environment.NewLine}");
            meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
            ViewData["Metadata"] = meta.ToString();
        }
    }
}
