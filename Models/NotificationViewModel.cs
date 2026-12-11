
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace NotifyWebApp.Models
{
    public class NotificationViewModel
    {
        [Required(ErrorMessage = "Укажите адрес получателя")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        public string Recipient { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите тему письма")]
        [StringLength(200, ErrorMessage = "Тема слишком длинная")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите текст сообщения")]
        [StringLength(5000, ErrorMessage = "Сообщение слишком длинное")]
        public string Message { get; set; } = string.Empty;

        public IFormFile? Attachment { get; set; }
    }
}
