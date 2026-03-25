using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Responses
{
    public class ComputerOrderCreateResponse
    {
        public int OrderComputerId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Request { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int TypePcId { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public string? ReplacementAttachment { get; set; }
        public DateTime Eta { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string? Po { get; set; }
        public string Status { get; set; }

        public List<RitmDto> Ritm { get; set; }
    }
}
