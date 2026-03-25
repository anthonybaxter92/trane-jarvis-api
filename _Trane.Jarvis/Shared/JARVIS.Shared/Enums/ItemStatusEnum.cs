using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Enums
{
    public enum ItemStatusEnum
    {
        InUse,            // Artículo asignado
        Available,        // Disponible
        Depot,            // Default
        Reserved,         // Reservado
        Maintenance,      // Mantenimiento
        Retired,          // Retirado
        PendingReturn,    // Pendiente de regresar al vendedor (Desasignado)
        Lost,             // Perdido
        Stolen,           // Robado
        Decommissioned,   // Baja
        NotReturned       // Not returned
    }
}
