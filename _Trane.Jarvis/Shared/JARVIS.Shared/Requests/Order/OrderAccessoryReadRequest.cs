using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    public class OrderAccessoryReadRequest
    {
        public int OrderId { get; set; } = 0;

        public string From { get; set; } = string.Empty;

        public string To { get; set; } = string.Empty;
    }
}
