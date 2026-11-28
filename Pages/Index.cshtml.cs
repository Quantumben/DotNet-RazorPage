using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorLearning.Pages;

public class IndexModel : PageModel
{
    public string Message { get; private set; } = string.Empty;
    public void OnGet()
    {
        Message = "Welcome to ASP.NET Core!";
    }
}
