using AppAPI.IServices;
using AppData.ViewModels.Mail;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace AppAPI.Services
{
    public class MailServices : IMailServices
    {
        private readonly MailSettings _mailSettings;

        public MailServices(IOptions<MailSettings> mailSettingsOptions)
        {
            _mailSettings = mailSettingsOptions.Value;
        }

        public async Task<bool> SendMail(MailData mailData)
        {
            try
            {
                var emailMessage = new MimeMessage();

                // From
                emailMessage.From.Add(new MailboxAddress(_mailSettings.SenderName, _mailSettings.SenderEmail));

                // To
                emailMessage.To.Add(new MailboxAddress(mailData.EmailToName, mailData.EmailToId));

                // Nếu mailData có Cc hoặc Bcc, bạn có thể thêm vào đây (nếu cần)
                // Ví dụ:
                // if (!string.IsNullOrEmpty(mailData.EmailCc))
                //     emailMessage.Cc.Add(new MailboxAddress("", mailData.EmailCc));
                // if (!string.IsNullOrEmpty(mailData.EmailBcc))
                //     emailMessage.Bcc.Add(new MailboxAddress("", mailData.EmailBcc));

                // Subject
                emailMessage.Subject = mailData.EmailSubject;

                // Body
                var bodyBuilder = new BodyBuilder
                {
                    TextBody = mailData.EmailBody
                    // Nếu muốn gửi HTML email thì có thể dùng HtmlBody = "<h1>Hello</h1>" ...
                };
                emailMessage.Body = bodyBuilder.ToMessageBody();

                using var smtpClient = new SmtpClient();

                // Kết nối với SMTP server
                await smtpClient.ConnectAsync(_mailSettings.Server, _mailSettings.Port, SecureSocketOptions.StartTls);

                // Xác thực tài khoản SMTP
                await smtpClient.AuthenticateAsync(_mailSettings.UserName, _mailSettings.Password);

                // Gửi mail
                await smtpClient.SendAsync(emailMessage);

                // Ngắt kết nối
                await smtpClient.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                // Có thể ghi log ex.Message để dễ debug hơn
                // Ví dụ: _logger.LogError(ex, "Lỗi khi gửi mail");

                return false;
            }
        }
    }
}
