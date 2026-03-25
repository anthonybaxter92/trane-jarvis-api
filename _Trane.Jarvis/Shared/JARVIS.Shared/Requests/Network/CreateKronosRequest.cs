using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests.Network
{
    public class CreateKronosRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Ip { get; set; } = string.Empty;
        public int PlantId { get; set; } 
		public int AreaId { get; set; } 
		public string PatchPanelName { get; set; } = string.Empty;
		public string NodeName { get; set; } = string.Empty;
		public string SwitchName { get; set; } = string.Empty;
		public string SwitchSerialNumber { get; set; } = string.Empty;
		public string PortName { get; set; } = string.Empty;
		public string IdfName { get; set; } = string.Empty;
		/// <summary>
		/// AssetId del swtich
		/// </summary>
		public string SwitchId { get; set; } = string.Empty;
		/// <summary>
		/// AssetId del PatchPanel
		/// </summary>
		public string PatchPanelId { get; set; } = string.Empty;

	}
}
