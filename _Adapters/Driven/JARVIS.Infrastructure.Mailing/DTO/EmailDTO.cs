using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Mailing.DTO
{
    /// <summary>
    /// EmailDTO
    /// </summary>
    public class EmailDTO
    {
        /// <summary>
        /// Subject
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Body
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// IsHtmlBody
        /// </summary>
        public bool IsHtmlBody { get; set; }

        /// <summary>
        /// To: email to (comma separated)
        /// </summary>
        public string To { get; set; }

        /// <summary>
        /// FromDisplayName
        /// </summary>
        public string FromDisplayName { get; set; }

        /// <summary>
        /// From: email from
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// UserAccount
        /// </summary>
        public string UserAccount { get; set; }

        /// <summary>
        /// PasswordAccount
        /// </summary>
        public string PasswordAccount { get; set; }

        /// <summary>
        /// ServerSMTP
        /// </summary>
        public string ServerSMTP { get; set; }

        /// <summary>
        /// Port
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// EnableSSL
        /// </summary>
        public bool EnableSSL { get; set; }

        /// <summary>
        /// Attachments
        /// </summary>
        public List<AttachmentsDTO> Attachments { get; set; }


    }
}
