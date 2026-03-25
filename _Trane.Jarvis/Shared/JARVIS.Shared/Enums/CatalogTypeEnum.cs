using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Enums
{
    public enum CatalogTypeEnum
    {
        [Description("Áreas")]
        Area,

        [Description("Capacidades móviles")]
        MobileCapacity,

        [Description("Operadores")]
        Carrier,

        [Description("Proveedores de servicios de Internet")]
        Itsp,

        [Description("Marcas")]
        Brand,

        [Description("Métodos de adquisición")]
        AdquisitionMethod,

        [Description("Unidades organizacionales")]
        Ou,

        [Description("Planes móviles")]
        MobilePlan,

        [Description("Proveedores")]
        Provider,

        [Description("Artículos")]
        Article,

        [Description("Tipos de PC")]
        PcType,

        [Description("Modelos")]
        Model,

        [Description("Plantas")]
        Plant,

        [Description("Empleados")]
        Employee,

        [Description("Estados de activo")]
        AssetStatus,

        
    }

}
