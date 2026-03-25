namespace JARVIS.Shared.DTOs;

public class ScannerResponse
{
	/// <summary>
	/// ScannerId
	/// </summary>
	public int ScannerId { get; set; }

	/// <summary>
	/// AssetId
	/// </summary>
	public string AssetId { get; set; } = string.Empty;
}
