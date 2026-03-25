using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Enums
{
    public enum OrderStatusEnum
    {
        [Description("Pendiente")]
        Pending,          // Pendiente
        
        [Description("Recibido")]
        Received,         // Recibido
        
        [Description("Pendiente Parcial")]
        PartialPending,   // Pendiente Parcial
        
        [Description("Cancelado")]
        Canceled          // Cancelado

    }
}
