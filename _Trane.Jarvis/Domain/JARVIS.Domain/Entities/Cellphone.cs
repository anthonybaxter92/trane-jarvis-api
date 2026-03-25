using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities
{
    /// <summary>
    /// Cellphone
    /// </summary>
    public class Cellphone : AssetDTO
    {

        /// <summary>
        /// BrandId
        /// </summary>
        public string BrandName { get; set; } = string.Empty;

        /// <summary>
        /// ModelId
        /// </summary>
        public string ModelName { get; set; } = string.Empty;

		/// <summary>
		/// CapacityId
		/// </summary>

		public int Capacity { get; set; }

        /// <summary>
        /// SerialNumber
        /// </summary>

        public string SerialNumber { get; set; } = string.Empty;

        /// <summary>
        /// Imei
        /// </summary>
        public string Imei { get; set; } = string.Empty;

        /// <summary>
        /// WarrantyEndDate
        /// </summary>

        public DateTime WarrantyEndDate { get; set; }


        /// <summary>
        /// Comments
        /// </summary>

        public string Comments { get; set; } = string.Empty;    

    }
}
