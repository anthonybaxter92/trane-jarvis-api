using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    public class OrderAccessoryReceiveRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Invoice { get; set; } = string.Empty;

        public string InvoiceDate { get; set; } = string.Empty;

        public int ProviderId { get; set; }

        public int ArticleId { get; set; }

        public string ModelName { get; set; } = string.Empty;

		public string AccessorySerialNumber { get; set; } = string.Empty;

        public string CpoRitm { get; set; } = string.Empty;

		public string RemissionRitm { get; set; } = string.Empty;

		public string BarCode { get; set; } = string.Empty;
	}
}
