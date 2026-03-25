using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests.Network
{
    public class CreateVlanRequest
    {
        public string Title { get; set; }
        public string IpScope { get; set; }
        public int AreaId { get; set; }
        public string FixedRange { get; set; }
        public string DynamicRange { get; set; }
        public string SubnetMask { get; set; }
        public string Gateway { get; set; }
		public DateTime? DeletedAt { get; set; }
	}
}
