using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Mailing.DTO
{
    /// <summary>
    /// ResultStreamMessageDTO
    /// </summary>
    public class ResultStreamMessageDTO
    {
        /// <summary>
        /// StreamObject
        /// </summary>
        public Stream StreamObject { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }
    }
}
