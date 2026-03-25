using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs;

public class PrinterResponse
{
	/// <summary>
	/// PrinterId
	/// </summary>
	public int PrinterId { get; set; }

	/// <summary>
	/// AssetId
	/// </summary>
	public string AssetId { get; set; }
}
