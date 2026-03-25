using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// CreateScannerRequest
    /// </summary>
    public class CreateScannerRequest
    {
        public int PlantId { get; set; }
        public int AreaId { get; set; }
        public bool OnVti { get; set; }
        public string StationName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string ScannerSerialNumber { get; set; } = string.Empty;
        public bool OnComputer { get; set; }
        public string ServiceTag { get; set; } = string.Empty;
        public bool Config { get; set; }
    }
}
