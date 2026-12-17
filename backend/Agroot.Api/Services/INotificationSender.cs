namespace Agroot.Api.Services;

public interface INotificationSender
{
    Task SendNotificationAsync(string message);
}
