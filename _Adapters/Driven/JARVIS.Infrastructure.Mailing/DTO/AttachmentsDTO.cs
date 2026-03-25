using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Mailing.DTO
{
    public class AttachmentsDTO
    {
        /// <summary>
        /// AttachmentName
        /// </summary>
        public string AttachmentName { get; set; }

        /// <summary>
        /// AttachmentExtension
        /// </summary>
        public string AttachmentExtension { get; set; }

        /// <summary>
        /// AttachmentContentType
        /// </summary>
        public string AttachmentContentType { get; set; }

        /// <summary>
        /// AttachmentStream
        /// </summary>
        public Stream AttachmentStream { get; set; }
    }
}
