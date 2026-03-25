using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Responses.Items
{
    /// <summary>
    /// ItemListResponse
    /// </summary>
    public class ItemListResponse
    {
        //public List<InventoryListDTO> InventoryList { get; set; }
        public int Assigned { get; set; }
        public int Unassigned { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public int Lost { get; set; }
        public List<object> Items { get; set; }


    }
}
