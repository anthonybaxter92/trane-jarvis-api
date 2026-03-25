namespace JARVIS.Shared.DTOs;

public class AccessoryResponseDTO
{
	public string AssetId { get; set; } = string.Empty;

	/// <summary>
	/// InvoiceNumber
	/// </summary>
	public string InvoiceNumber { get; set; } = string.Empty;

	/// <summary>
	/// InvoiceDate
	/// </summary>
	public DateTime InvoiceDate { get; set; }

	/// <summary>
	/// SerialNumber
	/// </summary>
	public string AccessorySerialNumber { get; set; } = string.Empty;

	/// <summary>
	/// BrandName
	/// </summary>
	public string BrandName { get; set; } = string.Empty;

	/// <summary>
	/// ProviderName
	/// </summary>
	public string ProviderName { get; set; } = string.Empty;

	/// <summary>
	/// ArticleTypeName
	/// </summary>
	public string ArticleTypeName { get; set; } = string.Empty;

	/// <summary>
	/// ModelName
	/// </summary>
	public string ModelName { get; set; } = string.Empty;

}
