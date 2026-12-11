using Microsoft.AspNetCore.Mvc;
using NotifyWebApp.Models;
using NotifyWebApp.Services;

namespace NotifyWebApp.Controllers;

public class HomeController(IEmailSender email, TelegramSender telegram, NotificationLog log,
    ILogger<HomeController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index(DeliveryChannel channel = DeliveryChannel.Email) =>
        View(new NotificationViewModel { Channel = channel == DeliveryChannel.Telegram ? channel : DeliveryChannel.Email });

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(100 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
    public async Task<IActionResult> Index(NotificationViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        string channel = model.Channel.ToString();
        string status;
        string result;
        bool success;
        try
        {
            if (model.Channel == DeliveryChannel.Email)
                await email.SendAsync(model.Recipient, model.Subject!, model.Message, model.Attachment);
            else
                await telegram.SendAsync(model.Recipient, model.Message, model.Attachment, HttpContext.RequestAborted);
            result = "Успешно";
            status = $"Уведомление отправлено ({channel}).";
            success = true;
        }
        catch (Exception ex)
        {
            // HTTP exceptions can include the bot token in the request URI.
            logger.LogWarning("Сбой отправки через {Channel}: {ErrorType}", channel, ex.GetType().Name);
            result = "Ошибка отправки";
            status = $"Отправка не подтверждена ({channel}). Проверьте получателя, подключение и настройки сервиса.";
            success = false;
        }
        try
        {
            await log.WriteAsync(channel, model.Recipient, result);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            status += " Запись в журнал недоступна.";
            logger.LogError("Не удалось записать результат в журнал.");
        }
        TempData["StatusMessage"] = status;
        TempData["StatusType"] = success ? "success" : "danger";
        return RedirectToAction(nameof(Index), new { channel = model.Channel });
    }
}
