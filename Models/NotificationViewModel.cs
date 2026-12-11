using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace NotifyWebApp.Models;

public enum DeliveryChannel { Email, Telegram }

public class NotificationViewModel : IValidatableObject
{
    public const long MaxFileBytes = 10 * 1024 * 1024;
    [EnumDataType(typeof(DeliveryChannel))]
    public DeliveryChannel Channel { get; set; }
    [Required(ErrorMessage = "Укажите получателя.")]
    public string Recipient { get; set; } = "";
    public string? Subject { get; set; }
    [Required(ErrorMessage = "Введите текст сообщения.")]
    public string Message { get; set; } = "";
    public IFormFile? Attachment { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Recipient.Any(char.IsControl))
            yield return new("Недопустимый символ в адресе.", [nameof(Recipient)]);
        if (Channel == DeliveryChannel.Email)
        {
            if (!new EmailAddressAttribute().IsValid(Recipient) ||
                !System.Net.Mail.MailAddress.TryCreate(Recipient, out var address) ||
                address.Address != Recipient)
                yield return new("Введите адрес электронной почты.", [nameof(Recipient)]);
            if (string.IsNullOrWhiteSpace(Subject) || Subject.Length > 200 || Subject.Any(char.IsControl))
                yield return new("Введите тему письма длиной до 200 символов.", [nameof(Subject)]);
        }
        else if (!Regex.IsMatch(Recipient, @"\A(?:-?[1-9][0-9]{0,18}|@[A-Za-z][A-Za-z0-9_]{4,31})\z"))
            yield return new("Укажите числовой ID чата или @имя канала.", [nameof(Recipient)]);

        int limit = Channel == DeliveryChannel.Email ? 5000 : Attachment == null ? 4096 : 1024;
        if (Message.Length > limit)
            yield return new($"Допустимая длина сообщения — до {limit} символов.", [nameof(Message)]);
        if (Attachment is { Length: 0 } or { Length: > MaxFileBytes })
            yield return new("Выберите непустой файл размером до 10 МБ.", [nameof(Attachment)]);
    }
}
