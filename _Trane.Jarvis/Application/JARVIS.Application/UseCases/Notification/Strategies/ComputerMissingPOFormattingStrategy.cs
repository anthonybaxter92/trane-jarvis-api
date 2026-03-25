using JARVIS.Application.UseCases.Notification.Behaviours;
using JARVIS.Infrastructure.Mailing.DTO;
using JARVIS.Infrastructure.Mailing.Services;
using JARVIS.Shared.Enums;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Notification.Strategies
{
    public class ComputerMissingPOFormattingStrategy : INotificationFormattingBehaviour
    {

        private readonly IMailingService _mailingService;

        // Inyectar el servicio de Mailing
        public ComputerMissingPOFormattingStrategy(IMailingService mailingService)
        {
            _mailingService = mailingService;
        }

        public async Task<string> Execute(string data)
        {

           //se deserializa data al tipo correspondienteDEseriualziasr data

            var templatesPath = "UseCases/Notification/Templates";
            var ComputerMissingPOName = "ComputerMissingPO.html";

            string html = System.IO.File.ReadAllText(Path.Join(templatesPath, ComputerMissingPOName));

            //hacer string.format para meter los datos de data al html
           //string html2 =  string.Format(html, ComputerMissingPODTO.Request);

            // Ahora que tienes el HTML, creas el DTO para el correo
           //configurar objeto emaildto, se deberian traer de ConfigParams por ej el cual ya mapea de appsetting json, seria crear la estructura de datos del email ahi
            EmailDTO email = new EmailDTO
            {
                To = "recipient@example.com",
                Subject = "Alerta: Computadora sin PO",
                Body = html,
                 EnableSSL = true,
                  IsHtmlBody = true,
                   ServerSMTP = "gmail.smtp",
                   Port = 587,
                    From ="a@gmail.com",
                     FromDisplayName= "a",
                      PasswordAccount ="",
                       UserAccount = "as"
                   //,
            };

            // Llamas al servicio de Mailing para enviar el correo
            await _mailingService.SendEmailAsync(email, MailingStrategyTypeEnum.Html);

            return "Correo enviado exitosamente";

        }
    }
}
