using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// CreatePhoneRequest
    /// </summary>
    public class CreateCellphoneRequest
    {
        /// <summary>
        /// Brand name
        /// </summary>
        public string BrandName { get; set; }

        /// <summary>
        /// Model name
        /// </summary>
        public string ModelName { get; set; }

        /// <summary>
        /// Capacity
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// SerialNumber
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// Imei
        /// </summary>
        public string Imei { get; set; }

        /// <summary>
        /// WarrantyEndDate
        /// </summary>
        public DateTime WarrantyEndDate { get; set; }

        /// <summary>
        /// Comments
        /// </summary>
        public string Comments { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public string Status { get; set; }
    }
}
