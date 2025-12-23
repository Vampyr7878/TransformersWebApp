using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TransformersWebApp.Data;

namespace TransformersWebApp.Areas.Admin.Controllers
{
    public class AdminController(AppDbContext db, IWebHostEnvironment environment) : Controller
    {
        private readonly AppDbContext db = db;
        private readonly IWebHostEnvironment environment = environment;

        [HttpPost]
        public IActionResult AddImage([FromBody] ImgData data)
        {
            if (data == null)
            {
                return BadRequest("Bad");
            }
            if (data.Image == "/images/Pictures/Drop.jpg")
            {
                return NoContent();
            }
            try
            {
                byte[] bytes = Convert.FromBase64String(data.Image.Split(',')[1]);
                string filename = Path.Combine(environment.WebRootPath, @$"images\Temp\{data.Name.Replace(" ", "")}.jpg");
                string dir = Path.GetDirectoryName(filename);
                Directory.CreateDirectory(dir);
                System.IO.File.WriteAllBytes(filename, bytes);
            }
            catch
            {
                return BadRequest("Bad");
            }
            return Ok("OK");
        }

        [HttpPost]
        public IActionResult AddFigure([FromBody] Figure figure)
        {
            if (figure == null)
            {
                return BadRequest("Bad");
            }
            try
            {
                Data.Figure f = new()
                {
                    Name = figure.Name,
                    Subname = string.IsNullOrEmpty(figure.Subname) ? null : figure.Subname,
                    Faction = figure.Faction,
                    Toyline = figure.Toyline,
                    Year = figure.Year,
                    Type = (FigureType)figure.Type
                };
                db.Figures.Add(f);
                db.SaveChanges();
                foreach (var picture in figure.Pictures)
                {
                    if (string.IsNullOrEmpty(picture))
                    {
                        continue;
                    }
                    Picture p = new()
                    {
                        Description = picture,
                        Image = $"{picture.Replace(" ", "")}.jpg",
                        Figure = f.ID
                    };
                    db.Add(p);
                }
                foreach (var accessory in figure.Accessories)
                {
                    if (string.IsNullOrEmpty(accessory))
                    {
                        continue;
                    }
                    Accessory a = new()
                    {
                        Name = accessory,
                        Picture = $"{accessory.Replace(" ", "")}.jpg",
                        Figure = f.ID,
                        Have = true
                    };
                    db.Add(a);
                }
                db.SaveChanges();
                string temp = Path.Combine(environment.WebRootPath, @"images\Temp");
                string dest = Path.Combine(environment.WebRootPath, @$"images\Pictures\{f.ID}");
                Directory.Move(temp, dest);
            }
            catch
            {
                return BadRequest("Bad");
            }
            return Ok("OK");
        }

        [HttpPost]
        public ActionResult HaveFigure([FromBody]FigureBool have)
        {
            var figure = db.Checklists.FirstOrDefault(c => c.ID == have.Figure);
            if (figure == null)
            {
                return BadRequest();
            }
            figure.Have = have.Value;
            db.SaveChanges();
            return Ok("OK");
        }

        [HttpPost]
        public ActionResult WantFigure([FromBody] FigureBool want)
        {
            var figure = db.Checklists.FirstOrDefault(c => c.ID == want.Figure);
            if (figure == null)
            {
                return BadRequest();
            }
            figure.Want = want.Value;
            figure.Have = want.Value ? figure.Have : false;
            db.SaveChanges();
            return Ok("OK");
        }

        public class ImgData
        {
            public string Name { get; set; }
            public string Image { get; set; }
        }

        public class Figure
        {
            public int Faction { get; set; }
            public string Name { get; set; }
            public string Subname { get; set; }
            public int Toyline { get; set; }
            public int Year { get; set; }
            public int Type { get; set; }
            public List<string> Pictures { get; set; }
            public List<string> Accessories { get; set; }
        }

        public class FigureBool
        {
            public int Figure { get; set; }
            public bool Value { get; set; }
        }
    }
}
