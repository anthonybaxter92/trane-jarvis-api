using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Domain.Entities
{
    public class Computer : AssetDTO
    {
        public string SerialNumber { get; set; }
        public string PcTypeName { get; set; }
        public string ModelName { get; set; }
        public string Ip { get; set; }
        public string OuName { get; set; }
        public int PlantId { get; set; }
        public int AreaId { get; set; }
        public string StationName { get; set; }
        public string PatchPanelName { get; set; }
        public string NodeName { get; set; }
        public string SwitchName { get; set; }
        public string PortName { get; set; }
        public string Comments { get; set; }
        public bool EnforcementOT { get; set; }
        public string Apps { get; set; }

    }
}
