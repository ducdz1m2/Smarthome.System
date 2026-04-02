using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using Smarthome.Application.DTOs.Content;

namespace Smarthome.Application.Services.Identity
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string toName, string resetLink);
        Task SendContactEmailAsync(ContactDto contact);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config) => _config = config;

        public async Task SendPasswordResetEmailAsync(string toEmail, string toName, string resetLink)
        {
            var cfg = _config.GetSection("Email");
            var host = cfg["SmtpHost"] ?? "smtp.gmail.com";
            var port = int.Parse(cfg["SmtpPort"] ?? "587");
            var sender = cfg["SenderEmail"]!;
            var senderName = cfg["SenderName"] ?? "SmartHome";
            var password = cfg["Password"]!;

            var body = $@"
<div style='font-family:sans-serif;max-width:520px;margin:auto;padding:32px;border:1px solid #e2e8f0;border-radius:12px;'>
  <h2 style='color:#1e293b;margin-bottom:8px;'>Đặt lại mật khẩu</h2>
  <p style='color:#475569;'>Xin chào <strong>{toName}</strong>,</p>
  <p style='color:#475569;'>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.</p>
  <div style='text-align:center;margin:32px 0;'>
    <a href='{resetLink}'
       style='background:#72AEC8;color:#fff;padding:14px 32px;border-radius:8px;text-decoration:none;font-weight:600;font-size:16px;'>
      Đặt lại mật khẩu
    </a>
  </div>
  <p style='color:#94a3b8;font-size:13px;'>Link có hiệu lực trong <strong>1 giờ</strong>. Nếu bạn không yêu cầu, hãy bỏ qua email này.</p>
  <hr style='border:none;border-top:1px solid #e2e8f0;margin:24px 0;'>
  <p style='color:#cbd5e1;font-size:12px;text-align:center;'>SmartHome Shop</p>
</div>";

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(sender, password),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(sender, senderName),
                Subject = "Đặt lại mật khẩu - SmartHome",
                Body = body,
                IsBodyHtml = true
            };
            mail.To.Add(new MailAddress(toEmail, toName));

            await client.SendMailAsync(mail);
        }

        public async Task SendContactEmailAsync(ContactDto contact)
        {
            var cfg = _config.GetSection("Email");
            var host = cfg["SmtpHost"] ?? "smtp.gmail.com";
            var port = int.Parse(cfg["SmtpPort"] ?? "587");
            var sender = cfg["SenderEmail"]!;
            var senderName = cfg["SenderName"] ?? "SmartHome";
            var password = cfg["Password"]!;

            // Gửi email cho Admin (hoặc người nhận cấu hình)
            var adminEmail = cfg["SenderEmail"]!; // Ở đây gửi về chính email của shop

            var body = $@"
<div style='font-family:sans-serif;max-width:600px;margin:auto;padding:32px;border:1px solid #e2e8f0;border-radius:12px;'>
  <h2 style='color:#1e293b;margin-bottom:8px;'>Tin nhắn liên hệ mới</h2>
  <p style='color:#475569;'>Bạn nhận được một tin nhắn liên hệ từ khách hàng qua website.</p>
  <div style='background:#f8fafc;padding:24px;border-radius:8px;margin:24px 0;'>
    <p><strong>Họ tên:</strong> {contact.Name}</p>
    <p><strong>Email:</strong> {contact.Email}</p>
    <p><strong>Điện thoại:</strong> {contact.Phone}</p>
    <p><strong>Chủ đề:</strong> {contact.Subject}</p>
    <hr style='border:none;border-top:1px solid #e2e8f0;margin:16px 0;'>
    <p><strong>Nội dung:</strong></p>
    <p style='white-space: pre-wrap;'>{contact.Message}</p>
  </div>
  <hr style='border:none;border-top:1px solid #e2e8f0;margin:24px 0;'>
  <p style='color:#cbd5e1;font-size:12px;text-align:center;'>SmartHome Shop - Hệ thống thông báo tự động</p>
</div>";

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(sender, password),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(sender, senderName),
                Subject = $"[Liên hệ] {contact.Subject} - {contact.Name}",
                Body = body,
                IsBodyHtml = true
            };
            mail.To.Add(new MailAddress(adminEmail));

            // Có thể thêm Reply-To để admin dễ dàng trả lời khách hàng
            mail.ReplyToList.Add(new MailAddress(contact.Email, contact.Name));

            await client.SendMailAsync(mail);
        }
    }
}
