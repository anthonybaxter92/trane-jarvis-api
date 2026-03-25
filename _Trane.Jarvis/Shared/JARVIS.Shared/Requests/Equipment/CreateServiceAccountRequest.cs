using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// CreateServiceAccountsRequest
    /// </summary>
    public class CreateServiceAccountRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string LastPassword { get; set; } = string.Empty;
        public int PlantId { get; set; }
        public int Quantity { get; set; }
    }
}
