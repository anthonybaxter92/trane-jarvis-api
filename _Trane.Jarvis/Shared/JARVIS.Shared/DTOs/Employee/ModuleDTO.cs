using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
	public class ModuleDTO
	{
		public int ModuleId { get; set; }
		public string ModuleName { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public int Permission { get; set; }
	}
}
