using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.Collection.Pages
{
    public class IndexModel(AppDbContext db, IWebHostEnvironment environment) : PageModel
    {
        private readonly AppDbContext db = db;
        private readonly IWebHostEnvironment environment = environment;
        private readonly int pageSize = 30;

        public string Name { get; set; }
        public string Faction { get; set; }
        public int YearFrom { get; set; }
        public int YearTo { get; set; }
        public int Toyline { get; set; }
        public int Oldest { get; set; }
        public int Newest { get; set; }
        public List<Figure> Figures { get; set; }
        public List<Faction> Factions { get; set; }
        public List<Toyline> Toylines { get; set; }
        public List<Mode> Modes { get; set; }
        public List<List<int>> FigureModes { get; set; }
        public Dictionary<int, Picture> Pictures { get; set; }
        public int Count { get; set; }
        public int OnlyNormal { get; set; }
        public new int Page { get; set; }
        public int LastPage { get; set; }

        public ActionResult OnGet(int? pg, string name, string faction, int? yearfrom, int? yearto, int? toyline)
        {
            Page = pg == null ? 1 : pg.Value;
            if (Page < 1)
            {
                return Redirect($"/Collection?pg=1&name={name}&faction={faction}&yearfrom={yearfrom}&yearto={yearto}&toyline={toyline}");
            }
            Oldest = db.Figures.Min(f => f.Year);
            Newest = db.Figures.Max(f => f.Year);
            Factions = db.Factions.ToList();
            Toylines = db.Toylines.ToList();
            Modes = db.Modes.ToList();
            FigureModes = db.FigureModes.OrderBy(f => f.Figure).GroupBy(f => f.Figure).Select(g => g.OrderBy(m => m.ID).Select(m => m.Mode).ToList()).ToList();
            Name = string.IsNullOrEmpty(name) ? string.Empty : name;
            Faction = string.IsNullOrEmpty(faction) ? "any" : faction;
            YearFrom = yearfrom == null ? Oldest : yearfrom.Value;
            YearTo = yearto == null ? Newest : yearto.Value;
            Toyline = toyline == null ? 0 : toyline.Value;
            string query = CreateQuery();
            Figures = db.Figures.FromSqlRaw(query).ToList();
            Pictures = db.Pictures.Where(p => p.Description == "Face").ToDictionary(p => p.Figure);
            query = CreateQuery(true);
            Count = db.Figures.FromSqlRaw(query).Count();
            query = CreateQuery(true, true);
            OnlyNormal = db.Figures.FromSqlRaw(query).Count();
            LastPage = (int)Math.Ceiling((float)Count / pageSize);
            if (Page > LastPage)
            {
                return Redirect($"/Collection?pg={LastPage}&name={name}&faction={faction}&yearfrom={yearfrom}&yearto={yearto}&toyline={toyline}");
            }
            StringBuilder meta = new();
            meta.Append($"<meta property=\"og:title\" content=\"Collection\" />{Environment.NewLine}");
            meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
            ViewData["Metadata"] = meta.ToString();
            return Page();
        }

        public string GetImage(int figureID)
        {
            string placeholder = "/images/Pictures/Placeholder.jpg";
            if (Pictures[figureID].Image == null)
            {
                return placeholder;
            }
            string image = $"images/Pictures/{figureID}/{Pictures[figureID].Image}";
            string path = Path.Combine(environment.WebRootPath, image);
            if (System.IO.File.Exists(path))
            {
                return $"/{image}";
            }
            return placeholder;
        }

        private string CreateFilter()
        {
            StringBuilder filter = new();
            if (!string.IsNullOrEmpty(Name))
            {
                filter.Append($"(Name LIKE \"%{Name}%\" OR Subname LIKE \"%{Name}%\")");
            }
            if (Faction.ToLower() != "any")
            {
                filter.Append(filter.Length == 0 ? "" : " AND ");
                var factions = Factions.Where(f => f.Name == Faction).ToList();
                filter.Append("Faction IN (");
                for (int i = 0; i <  factions.Count; i++)
                {
                    filter.Append(i == 0 ? $"{factions[i].ID}" : $", {factions[i].ID}");
                }
                filter.Append(")");
            }
            if (YearFrom > Oldest)
            {
                filter.Append(filter.Length == 0 ? "" : " AND ");
                filter.Append($"Year >= {YearFrom}");
            }
            if (YearTo < Newest)
            {
                filter.Append(filter.Length == 0 ? "" : " AND ");
                filter.Append($"Year <= {YearTo}");
            }
            if (Toyline > 0)
            {
                filter.Append(filter.Length == 0 ? "" : " AND ");
                filter.Append($"Toyline = {Toyline}");
            }
            return filter.ToString();
        }

        private string CreateQuery(bool all = false, bool onlyNormal = false)
        {
            StringBuilder query = new();
            string filter = CreateFilter();
            query.Append("SELECT * FROM Figures");
            if (!string.IsNullOrEmpty(filter))
            {
                query.Append(" WHERE ");
                query.Append(filter);
            }
            if (onlyNormal)
            {
                query.Append(string.IsNullOrEmpty(filter) ? " WHERE " : " AND ");
                query.Append("Type = 0");
            }
            if (!all)
            {
                query.Append($" ORDER BY ID DESC LIMIT {pageSize} OFFSET {(Page - 1) * pageSize};");
            }
            return query.ToString();
        }
    }
}
