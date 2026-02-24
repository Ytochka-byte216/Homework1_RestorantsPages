using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication2.Pages
{
    public class PrivacyModel : PageModel
    {
        public PrivacyModel(ILogger<PrivacyModel> logger)
        {
           // _logger = logger;
        }
        public void OnGet()
        {
            //DateTime.Now;
        }
    }

}
