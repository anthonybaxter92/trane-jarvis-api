using JARVIS.Infrastructure.Mailing.Context.Behaviours;
using JARVIS.Infrastructure.Mailing.Context.Strategies;
using JARVIS.Infrastructure.Mailing.Context;
using JARVIS.Infrastructure.Mailing.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wkhtmltopdf.NetCore;
using JARVIS.Shared.Enums;
using System.Text.Json;
using JARVIS.Shared.Config;
using Microsoft.Extensions.Options;

namespace JARVIS.Infrastructure.Mailing.Services
{
    public interface IMailingService
    {
        Task SendEmailAsync(EmailDTO request, MailingStrategyTypeEnum strategy);
    }
    public class MailingService : IMailingService
    {
        //private readonly IGeneratePdf _generatePdf;

        //public MailingService(IGeneratePdf generatePdf)
        //{
        //    _generatePdf = generatePdf;
        //}

        public async Task SendEmailAsync(EmailDTO request, MailingStrategyTypeEnum strategy)
        {
            IMailingSend mailingStrategy = strategy switch
            {
                MailingStrategyTypeEnum.Html => new MailingSendHtml(),
                //MailingStrategyTypeEnum.HtmlWithPdf => new MailingSendHtmlWithPdf(_settings, _generatePdf),
                //MailingStrategyTypeEnum.PlainText => new MailingSendPlainText(_settings, _generatePdf),
                //MailingStrategyTypeEnum.PlainTextWithPdf => new MailingSendPlainTextWithPdf(_settings, _generatePdf),
                _ => throw new ArgumentOutOfRangeException(nameof(strategy), "Estrategia no válida")
            };

            await new MailingContext(mailingStrategy).SendAsync(request);
        }
    }


}
