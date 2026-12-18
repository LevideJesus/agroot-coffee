using System.Net.Http.Json;

namespace Agroot.Api.Services;

public class TelegramNotificationSender : INotificationSender
{
    private readonly HttpClient _httpClient;
    private readonly string _chatId;
    private readonly string  _token;
    public TelegramNotificationSender(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _token = config["Telegram:BotToken"] ?? throw new InvalidOperationException("Telegram:BotToken not found");
        _chatId = config["Telegram:ChatId"] ?? throw new InvalidOperationException("Telegram:ChatId not found");
    }   

    public async Task SendNotificationAsync(string message)
    {
        var response = await _httpClient.PostAsJsonAsync($"https://api.telegram.org/bot{_token}/sendMessage", 
            new {text = message,
                chat_id = _chatId});

        response.EnsureSuccessStatusCode();    
    }
}
