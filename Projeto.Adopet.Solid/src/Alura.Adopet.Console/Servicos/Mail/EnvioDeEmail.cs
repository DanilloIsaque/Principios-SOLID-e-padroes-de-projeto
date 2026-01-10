
using Alura.Adopet.Console.Results;
using Alura.Adopet.Console.Servicos.Abstracoes;
using Alura.Adopet.Console.Settings;
using FluentResults;
using System.Net;
using System.Net.Mail;

namespace Alura.Adopet.Console.Servicos.Mail
{
    public static class EnvioDeEmail
    {
        private static IMailService CriarMailService()
        {
            MailSettings settings = Configurations.MailSettings;
            SmtpClient smtp = new()
            {
                Host = settings.Servidor,
                Port = settings.Porta,
                Credentials = new NetworkCredential(settings.Usuario, settings.Senha),
                EnableSsl = true,
                UseDefaultCredentials = false
            };
            return new SmtpClientMailService(smtp);
        }

        public static void Disparar(Result resultado)
        {
            ISuccess success = resultado.Successes.FirstOrDefault();
            if (success is null) return;
            if (success is SuccessWithPets sucesso)
            {
                var email = CriarMailService();
                email.SendMailAsync(
                     from: "no-reply@danillo.com.br",
                     title: $"[Adopet] {sucesso.Message}",
                     to: "testedanillo12@gmail.com",
                     body: $"Foram importados {sucesso.Data.Count()} pets .");
            }
        }
    }
}
