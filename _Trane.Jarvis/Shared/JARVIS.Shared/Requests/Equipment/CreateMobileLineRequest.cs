using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// CreateMobileLineRequest
    /// </summary>
    public class CreateMobileLineRequest
    {
        public string LineNumber { get; set; }

        public string SIM { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string CarrierName { get; set; } = string.Empty;

        public string Plans { get; set; } = string.Empty;

        public decimal MonthlyRent { get; set; }

        public string Comments { get; set; } = string.Empty;

        public string StatusName { get; set; } = "Depot";
    }
}
