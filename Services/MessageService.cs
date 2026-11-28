namespace RazorLearning.Services;

public class MessageService : IMessageService
{
    public string GetMessage()
    {
        return "Hello from the service layer!";
    }
}