using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    /// <summary>
    /// PhoneDTO
    /// </summary>
    public class CellPhoneResponseDTO
    {
        public string Id { get; set; }
        public string AssignedTo { get; set; }
        public string UserId { get; set; }
        public string Imei { get; set; }
        public string SerialNumber { get; set; }
        public string Brand { get; set; }
        public string Capacity { get; set; }
        public string Model { get; set; }

        public string Status { get; set; }
    }
}
