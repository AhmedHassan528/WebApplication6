using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using NuGet.Protocol.Plugins;

namespace WebApplication3.MailSetting
{
    public class EmailSender : IEmailSender
    {
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            try
            {
                var MimeEmail = new MimeMessage
                {
                    Sender = MailboxAddress.Parse("zoser528@gmail.com"),
                    Subject = subject
                };

                MimeEmail.To.Add(MailboxAddress.Parse(email));

                var builder = new BodyBuilder();
                builder.HtmlBody = htmlMessage;
                MimeEmail.Body = builder.ToMessageBody();
                MimeEmail.From.Add(new MailboxAddress("Confirm Email", "zoser528@gmail.com"));


                using var smtp = new SmtpClient();
                smtp.Connect("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
                smtp.Authenticate("zoser528@gmail.com", "ific jdmd fzao beyq");
                await smtp.SendAsync(MimeEmail);
                smtp.Disconnect(true);

            } catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }

        }
    }
}
