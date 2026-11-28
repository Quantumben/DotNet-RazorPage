using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorLearning.Services;

namespace RazorLearning.Pages;

public class IndexModel : PageModel
{
    private readonly IMessageService _messageService;

    public string Message { get; private set; } = "";

    public IndexModel(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public void OnGet()
    {
        Message = _messageService.GetMessage();
    }

}
