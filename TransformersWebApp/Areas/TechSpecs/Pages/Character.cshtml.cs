using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.TechSpecs.Pages
{
    public class CharacterModel(AppDbContext db) : PageModel
    {
        private readonly AppDbContext db = db;

        public CharacterSpecs Character { get; set; }

        public ActionResult OnGet(int? id)
        {
            if (id != null)
            {
                var specs = db.Characters
                    .Join(db.Factions, c => c.Faction, f => f.ID, (c, f) => new { c.ID, Character = c, Faction = f })
                        .Join(db.TechSpecs, c => c.ID, t => t.ID, (c, t) => new { c.ID, c.Character, c.Faction, TechSpecs = t })
                            .FirstOrDefault(c => c.ID == id);
                if (specs == null)
                {
                    return NotFound();
                }
                Character = new CharacterSpecs
                {
                    ID = specs.ID,
                    Name = Regex.Replace(specs.Character.Name, " \\(.+\\)", ""),
                    Faction = specs.Faction.Name,
                    Logo = specs.Faction.Logo,
                    Function = specs.Character.Function,
                    Bio = specs.Character.Bio,
                    Image = specs.TechSpecs.Image,
                    Crop = specs.TechSpecs.Crop,
                    Strength = specs.TechSpecs.Strength,
                    Intelligence = specs.TechSpecs.Intelligence,
                    Speed = specs.TechSpecs.Speed,
                    Endurance = specs.TechSpecs.Endurance,
                    Rank = specs.TechSpecs.Rank,
                    Courage = specs.TechSpecs.Courage,
                    Firepower = specs.TechSpecs.Firepower,
                    Skill = specs.TechSpecs.Skill
                };
                StringBuilder meta = new();
                meta.Append($"<meta property=\"og:title\" content=\"{Character.Name}\" />{Environment.NewLine}");
                meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
                meta.Append($"<meta property=\"og:image\" content=\"/images/{Character.Image}\" />{Environment.NewLine}");
                ViewData["Metadata"] = meta.ToString();
                return Page();
            }
            else
            {
                return BadRequest();
            }
        }

        public string PrintStat(float stat)
        {
            float round = (float)Math.Floor(stat);
            if (stat.ToString().Contains(".99"))
            {
                return round.ToString() + "+";
            }
            return stat.ToString("0.0");
        }

        public class CharacterSpecs
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Faction { get; set; }
            public string Logo { get; set; }
            public string Function { get; set; }
            public string Bio { get; set; }
            public string Image { get; set; }
            public string Crop { get; set; }
            public float Strength { get; set; }
            public float Intelligence { get; set; }
            public float Speed { get; set; }
            public float Endurance { get; set; }
            public float Rank { get; set; }
            public float Courage { get; set; }
            public float Firepower { get; set; }
            public float Skill { get; set; }
        }
    }
}
