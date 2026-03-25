using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Enums
{
    /// <summary>
    /// AssetTypeEnum
    /// </summary>
    public enum AssetTypeEnum
    {
        [Description("Celulares")]
        Cellphones = 1,

        [Description("Líneas celulares")]
        MobileLines = 2,

        [Description("Accesorios")]
        Accessories = 3,

        [Description("Computadoras")]
        Computers = 4,

        [Description("Handhelds")]
        Handhelds = 5,

        [Description("Cuentas de servicio")]
        ServiceAccounts = 6,

        [Description("Otros dispositivos")]
        OtherDevices = 7,


        [Description("Candados")]
        PadLock = 8,

        [Description("Impresoras")]
        Printers = 9,

        [Description("Scanners")]
        Scanners = 10,

        [Description("Switches")]
        Switches = 11,

        [Description("UPS")]
        UPS = 12,

        [Description("VLANS")]
        VLANS = 13,

        [Description("Access Point")]
        AccessPoints = 14,

        [Description("Kronos")]
        Kronos = 15,

        [Description("IDF")]
        IDF = 16,

        [Description("Dispositivos OT")]
        OTDevices = 17,

        [Description("CCTV")]
        CCTV = 18,

        [Description("Patch panel")]
        PatchPanel = 19
    }

    /// <summary>
    /// AssetCategoryEnum
    /// </summary>
    public enum AssetCategoryEnum
    {
        Equipment = 1,
        Networks = 2
    }
}
