
using Alura.Adopet.Console.Servicos.Abstracoes;
using System.Net.Mail;

namespace Alura.Adopet.Console.Servicos.Mail
{
    public class SmtpClientMailService : IMailService
    {
        private readonly SmtpClient _smtpClient;

        public SmtpClientMailService(SmtpClient smtpClient)
        {
            _smtpClient = smtpClient;
        }

        public Task SendMailAsync(string from, string to, string title, string body)
        {
            MailMessage mailMessage = new()
            {
                From = new MailAddress(from),
                Subject = title,
                Body = body,
            };

            mailMessage.To.Add(new MailAddress(to));
            _smtpClient.Send(mailMessage);

            return Task.CompletedTask;
        }
    }
}
