using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Enums
{
    public enum ModelTypeEnum
    {
        [Description("Ap")]
        AccessPoint,

        [Description("Celulares")]
        MobilePhone,

        [Description("Computadoras")]
        Computer,

        [Description("Impresoras")]
        Printer,

        [Description("Lan")]
        LocalAreaNetwork,

        [Description("Scanner")]
        Scanner,

        [Description("Ups")]
        UninterruptiblePowerSupply
    }
}
