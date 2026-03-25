using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests.Network
{
    /// <summary>
    /// CreatePrinterRequest
    /// </summary>
    public class CreatePrinterRequest
    {
        public int PlantId { get; set; }
        public int AreaId { get; set; }
        public string StationName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string NodeName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string SwitchName { get; set; } = string.Empty;
        public string PortName { get; set; } = string.Empty;
        public string IdfName { get; set; } = string.Empty;
        public string Dpi { get; set; } = string.Empty;
        public bool Cutter { get; set; }
        public string CUPS { get; set; } = string.Empty;
        public string PrinterName { get; set; } = string.Empty;
        public string ConComputerST { get; set; } = string.Empty;
        public string Config { get; set; } = string.Empty;
        public bool Verify { get; set; }
        public DateTime DateVerify { get; set; }
        public string Interface { get; set; } = string.Empty;
        public bool MaintenancePolicy { get; set; }

        /// <summary>
        /// AssetId del Swtich
        /// </summary>
        public string SwitchId { get; set; } = string.Empty;
        /// <summary>
        /// AssetId del PatchPanel
        /// </summary>
        public string PatchPanelId { get; set; } = string.Empty;
    }
}
