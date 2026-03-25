using JARVIS.Infrastructure.Mailing.Context.Behaviours;
using JARVIS.Infrastructure.Mailing.DTO;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Mailing.Context
{
    public class MailingContext
    {
        private readonly IMailingSend _mailingSend;

        public MailingContext(IMailingSend mailingSend)
        {
            _mailingSend = mailingSend ?? throw new ArgumentNullException(nameof(mailingSend));
        }


        public async Task<MailingResponse> SendAsync(EmailDTO email)
        {
            return await _mailingSend.SendAsync(email);
        }
    }
}
