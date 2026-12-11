
using Microsoft.AspNetCore.Mvc;
using NotifyWebApp.Models;
using NotifyWebApp.Services;

namespace NotifyWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly NotificationLog _notificationLog;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IEmailSender emailSender,
            NotificationLog notificationLog,
            ILogger<HomeController> logger)
        {
            _emailSender = emailSender;
            _notificationLog = notificationLog;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new NotificationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(100 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
        public async Task<IActionResult> Index(
    NotificationViewModel model)
        {
            if (model.Attachment != null &&
                model.Attachment.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "Attachment",
                    "Размер файла не должен превышать 10 МБ.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _emailSender.SendAsync(
                    model.Recipient,
                    model.Subject,
                    model.Message,
                    model.Attachment);

                await _notificationLog.WriteAsync(
                    "Email",
                    model.Recipient,
                    "Успешно");

                TempData["StatusMessage"] =
                    "Уведомление успешно отправлено!";

                TempData["StatusType"] = "success";
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при отправке письма получателю {Recipient}",
                    model.Recipient);

                await _notificationLog.WriteAsync(
                    "Email",
                    model.Recipient,
                    "Ошибка отправки");

                TempData["StatusMessage"] =
                    "Не удалось отправить уведомление. Проверьте настройки почты.";

                TempData["StatusType"] = "danger";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
