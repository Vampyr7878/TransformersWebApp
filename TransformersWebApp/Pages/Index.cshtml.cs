using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Text;

namespace TransformersWebApp.Pages
{
    public class IndexModel : PageModel
    {
        public IndexModel()
        {
        }

        public void OnGet()
        {
            StringBuilder meta = new();
            meta.Append($"<meta property=\"og:title\" content=\"{ViewData["Title"]}\" />{Environment.NewLine}");
            meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
            ViewData["Metadata"] = meta.ToString();
        }
    }
}
