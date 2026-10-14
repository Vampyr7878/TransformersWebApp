using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.Collection.Pages
{
    public class FigureModel(AppDbContext db, IWebHostEnvironment environment) : PageModel
    {
        private readonly AppDbContext db = db;
        private readonly IWebHostEnvironment environment = environment;

        public FigureDetails Figure { get; set; }
        public List<Picture> Pictures { get; set; }
        public List<Accessory> Accessories { get; set; }

        public ActionResult OnGet(int? id)
        {
            if (id != null)
            {
                var details = db.Figures
                    .Join(db.Factions, t => t.Faction, f => f.ID, (t, f) => new { t.ID, Figure = t, Faction = f })
                        .Join(db.Toylines, f => f.Figure.Toyline, t => t.ID, (f, t) => new { f.ID, f.Figure, f.Faction, Toyline = t })
                            .FirstOrDefault(f => f.ID == id.Value);
                if (details == null)
                {
                    return NotFound();
                }
                var modes = db.FigureModes.Join(db.Modes, f => f.Mode, m => m.ID, (f, m) => new { f.ID, f.Figure, m.Name })
                    .Where(f => f.Figure == id.Value).OrderBy(f => f.ID).Select(f => f.Name);
                Accessories = db.Accessories.Where(a => a.Figure == id.Value).ToList();
                Pictures = db.Pictures.Where(p => p.Figure == id.Value && p.Description != "Face").ToList();
                Figure = new FigureDetails
                {
                    ID = details.ID,
                    Name = details.Figure.Name,
                    Subname = details.Figure.Subname,
                    Modes = modes.ToList(),
                    Faction = details.Faction.Name,
                    Logo = details.Faction.Logo,
                    Toyline = details.Toyline.Name,
                    Year = details.Figure.Year,
                    Type = details.Figure.Type
                };
                StringBuilder meta = new();
                meta.Append($"<meta property=\"og:title\" content=\"{Figure.Name}\" />{Environment.NewLine}");
                meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
                meta.Append($"<meta property=\"og:image\" content=\"/images/Pictures/{Figure.ID}/Face.jpg\" />{Environment.NewLine}");
                ViewData["Metadata"] = meta.ToString();
                return Page();
            }
            else
            {
                return BadRequest();
            }
        }

        public string GetImage(string picture)
        {
            string placeholder = "/images/Pictures/Placeholder.jpg";
            if (picture == null)
            {
                return placeholder;
            }
            string image = $"images/Pictures/{Figure.ID}/{picture}";
            string path = Path.Combine(environment.WebRootPath, image);
            if (System.IO.File.Exists(path))
            {
                return $"/{image}";
            }
            return placeholder;
        }

        public class FigureDetails
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Subname { get; set; }
            public List<string> Modes { get; set; }
            public string Faction { get; set; }
            public string Logo { get; set; }
            public string Toyline { get; set; }
            public int Year { get; set; }
            public FigureType Type {get;set;}
        }
    }
}
