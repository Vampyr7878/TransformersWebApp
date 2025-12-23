using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.Collection.Pages
{
    public class FilterModel(AppDbContext db) : PageModel
    {
        private readonly AppDbContext db = db;

        public string Name { get; set; }
        public string Faction { get; set; }
        public int YearFrom { get; set; }
        public int YearTo { get; set; }
        public int Toyline { get; set; }
        public int Oldest { get; set; }
        public int Newest { get; set; }
        public List<Faction> Factions { get; set; }
        public List<Toyline> Toylines { get; set; }

        public void OnGet(string name, string faction, int? yearfrom, int? yearto, int? toyline)
        {
            Oldest = db.Figures.Min(f => f.Year);
            Newest = db.Figures.Max(f => f.Year);
            Factions = db.Factions.ToList();
            Toylines = db.Toylines.ToList();
            Name = string.IsNullOrEmpty(name) ? string.Empty : name;
            Faction = string.IsNullOrEmpty(faction) ? "any" : faction;
            YearFrom = yearfrom == null ? Oldest : yearfrom.Value;
            YearTo = yearto == null ? Newest : yearto.Value;
            Toyline = toyline == null ? 0 : toyline.Value;
        }
    }
}
