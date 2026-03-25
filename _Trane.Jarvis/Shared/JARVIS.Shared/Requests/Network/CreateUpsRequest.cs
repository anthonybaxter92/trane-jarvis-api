using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests.Network
{
    /// <summary>
    /// CreateUpsRequest
    /// </summary>
    public class CreateUpsRequest
    {
        public int UpsId { get; set; }
        public string UpsTitle { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string UpsSerialNumber { get; set; } = string.Empty;
        public string IdfName { get; set; } = string.Empty;
        public string Ip { get; set; } = string.Empty;
        public string SwitchName { get; set; } = string.Empty;
        public string PortName { get; set; } = string.Empty;
        public string Coments { get; set; } = string.Empty;
		/// <summary>
		/// AssetId del swtich
		/// </summary>
		public string SwitchId { get; set; } = string.Empty;

	}
}
