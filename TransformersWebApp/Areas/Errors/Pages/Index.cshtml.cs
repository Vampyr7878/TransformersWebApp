using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TransformersWebApp.Util;

namespace TransformersWebApp.Areas.Errors.Pages
{
    public class IndexModel : PageModel
    {
        public string Error { get; set; }

        public ActionResult OnGet(int? code)
        {
            if (code == null)
            {
                return BadRequest();
            }
            Error = ErrorSrv.Errors[code.Value];
            return Page();
        }
    }
}
