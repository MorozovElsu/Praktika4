using System.Net.Http.Json;
using System.Text.Json;

namespace NotifyWebApp.Services;

public sealed class TelegramSender(HttpClient client, IConfiguration configuration)
{
    public async Task SendAsync(string recipient, string message, IFormFile? file, CancellationToken token)
    {
        string? botToken = configuration["Telegram:BotToken"];
        if (string.IsNullOrWhiteSpace(botToken))
            throw new InvalidOperationException("Не задан токен Telegram.");
        var method = file == null ? "sendMessage" : "sendDocument";
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(recipient), "chat_id");
        form.Add(new StringContent(message), file == null ? "text" : "caption");
        if (file != null)
            form.Add(new StreamContent(file.OpenReadStream()), "document", Path.GetFileName(file.FileName));
        using var response = await client.PostAsync($"bot{botToken}/{method}", form, token);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("Telegram отклонил запрос.");
        using var data = await response.Content.ReadFromJsonAsync<JsonDocument>(token);
        if (data == null || !data.RootElement.TryGetProperty("ok", out var ok) || ok.ValueKind != JsonValueKind.True)
            throw new InvalidOperationException("Telegram не подтвердил отправку.");
    }
}
