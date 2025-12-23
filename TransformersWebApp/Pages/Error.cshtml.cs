using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Diagnostics;
using System.Text;

namespace TransformersWebApp.Pages
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ErrorModel : PageModel
    {
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public ErrorModel()
        {
        }

        public void OnGet()
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            StringBuilder meta = new();
            meta.Append($"<meta property=\"og:title\" content=\"{ViewData["Title"]}\" />{Environment.NewLine}");
            meta.Append($"<meta property=\"og:description\" content=\"My Transformers Collection\" />{Environment.NewLine}");
            meta.Append($"<meta property=\"og:image\" content=\"/images/Placeholder.jpg\" />{Environment.NewLine}");
            ViewData["Metadata"] = meta.ToString();
        }
    }
}
