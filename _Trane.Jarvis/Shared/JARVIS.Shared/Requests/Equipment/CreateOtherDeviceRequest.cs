using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
	/// <summary>
	/// CreateOtherDeviceRequest
	/// </summary>
	public class CreateOtherDeviceRequest 
	{
		public string OtherDeviceName { get; set; } = string.Empty;
		public string SwitchName { get; set; } = string.Empty;
		public string PatchPanelName { get; set; } = string.Empty;
		public string NodeName { get; set; } = string.Empty;
		public string PortName { get; set; } = string.Empty;
		public int PlantId { get; set; }
		public string IdfName { get; set; } = string.Empty;
		public string VlanName { get; set; } = string.Empty;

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
