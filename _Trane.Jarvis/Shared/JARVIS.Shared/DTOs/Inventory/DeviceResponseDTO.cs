using JARVIS.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    public class InventoryDTO
    {
        public int InventoryId { get; set; }
        public string InventoryName { get; set; }

        public string AssetTypeName { get; set; }

        public int AssetTypeId { get; set; }
    }

    public class DeviceResponseDTO
    {
        public AssetTypeEnum ItemType { get; set; }
        public string ItemName { get; set; }
    }
}
