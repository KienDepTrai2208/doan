using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace KHOTEL.Services
{
    public class MailService
    {
        private readonly IConfiguration _config;
        public MailService(IConfiguration config)
        {
            _config = config;
        }
        public void SendMail(string toEmail, string subject, string body)
        {
            var email = _config["EmailSettings:Email"];
            var password = _config["EmailSettings:Password"];
            var host = _config["EmailSettings:Host"];
            var port = int.Parse(_config["EmailSettings:Port"]);

            var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(email, password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage(email, toEmail, subject, body)
            {
                IsBodyHtml = true
            };

            client.Send(mailMessage);
        }
    }
}
