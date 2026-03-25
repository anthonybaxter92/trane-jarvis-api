using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    public class CellphoneDTO : AssetDTO
    {



     

        /// <summary>
        /// BrandName
        /// </summary>
        public string BrandName { get; set; }

       

        /// <summary>
        /// ModelName
        /// </summary>
        public string ModelName { get; set; }

        /// <summary>
        /// CapacityId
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
        /// EndWarranty
        /// </summary>

        public DateTime EndWarranty { get; set; }


        /// <summary>
        /// Comments
        /// </summary>

        public string Comments { get; set; } = string.Empty;
    }
}
