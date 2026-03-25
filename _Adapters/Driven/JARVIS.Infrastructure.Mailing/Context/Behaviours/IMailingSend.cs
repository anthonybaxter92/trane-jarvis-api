using JARVIS.Infrastructure.Mailing.DTO;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Mailing.Context.Behaviours
{
    /// <summary>
    /// IMailingSend
    /// </summary>
    public interface IMailingSend
    {
        Task<MailingResponse> SendAsync(EmailDTO email);
    }
}
