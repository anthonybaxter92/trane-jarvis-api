using JARVIS.Infrastructure.Mailing.Context.Behaviours;
using JARVIS.Infrastructure.Mailing.DTO;
using JARVIS.Infrastructure.Mailing.Extensions;
using JARVIS.Shared.Config;
using JARVIS.Shared.Responses;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wkhtmltopdf.NetCore;

namespace JARVIS.Infrastructure.Mailing.Context.Strategies
{
    public class MailingSendHtml : IMailingSend
    {
        public async Task<MailingResponse> SendAsync(EmailDTO email)
        {
            // Envía el correo
            SendEmailExtension sender = new SendEmailExtension();
            bool success = await sender.SendEmailAsync(email);

            if (success)
                return new MailingResponse { Message = "Enviado exitosamente" };
            else
                return new MailingResponse { Message = "No se pudo enviar" };
        }
    }
}
