namespace Agroot.Api.Services;
public class ConsoleNotificationSender : INotificationSender
{
    public Task SendNotificationAsync(string message)
    {
        Console.WriteLine($"Would send: {message}");
        return Task.CompletedTask;
    }
}



