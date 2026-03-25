namespace JARVIS.Shared.DTOs;

public class UpsResponse
{
	/// <summary>
	/// PrinterId
	/// </summary>
	public int UpsId { get; set; }

	/// <summary>
	/// AssetId
	/// </summary>
	public string AssetId { get; set; } = string.Empty;
}
