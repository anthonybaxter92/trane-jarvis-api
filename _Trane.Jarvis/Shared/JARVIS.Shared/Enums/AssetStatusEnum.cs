using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Enums
{
    /// <summary>
    /// AssetStatus
    /// </summary>
    public enum AssetStatusEnum
    {
        InUse = 1,
        Available = 2,
        Depot = 3,
        Reserved = 4,
        Maintenance = 5,
        Retired = 6,
        PendingReturnToVendor = 7,
        Lost = 8,
        Stolen = 9,
        Decommissioned = 10,
        NotReturned = 11
    }

}
