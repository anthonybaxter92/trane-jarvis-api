using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// CreatePadLockRequest
    /// </summary>
    public class CreatePadLockRequest
    {
        public string PadLockName { get; set; } = string.Empty;
        public string Code1 { get; set; } = string.Empty;
        public string Code2 { get; set; } = string.Empty;
        public string Code3 { get; set; } = string.Empty;
        public string IdfName { get; set; } = string.Empty;
    }
}
