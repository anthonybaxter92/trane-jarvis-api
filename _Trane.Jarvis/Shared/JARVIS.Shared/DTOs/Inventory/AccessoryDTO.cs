using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    public class AccessoryDTO :AssetDTO
    {
        /// <summary>
        /// InvoiceNumber
        /// </summary>
        public string InvoiceNumber { get; set; } = string.Empty;

        /// <summary>
        /// InvoiceDate
        /// </summary>
        public DateTime InvoiceDate { get; set; }

        /// <summary>
        /// SerialNumber
        /// </summary>
        public string AccessorySerialNumber { get; set; } = string.Empty;

        /// <summary>
        /// BrandName
        /// </summary>
        public string BrandName { get; set; } = string.Empty;

        /// <summary>
        /// ModelName
        /// </summary>
        public string ModelName { get; set; } = string.Empty;

        /// <summary>
        /// ProviderName
        /// </summary>
        public string ProviderName { get; set; } = string.Empty;

        /// <summary>
        /// ArticleId
        /// </summary>
        public int ArticleId { get; set; }

        /// <summary>
        /// Cpo
        /// </summary>
        public string Cpo { get; set; } = string.Empty;

        /// <summary>
        /// CpoRitm
        /// </summary>
        public string CpoRitm { get; set; } = string.Empty;

        /// <summary>
        /// RemissionRitm
        /// </summary>
        public string RemissionRitm { get; set; } = string.Empty;

        /// <summary>
        /// RITMReceivedDate
        /// </summary>
        public DateTime RITMReceivedDate { get; set; }
    }
}
