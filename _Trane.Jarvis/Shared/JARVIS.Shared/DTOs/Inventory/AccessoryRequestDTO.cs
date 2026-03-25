namespace JARVIS.Shared.DTOs;

public class AccessoryRequestDTO
{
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
	public string SerialNumber { get; set; } = string.Empty;

	/// <summary>
	/// BrandName
	/// </summary>
	public string BrandName { get; set; } = string.Empty;

	/// <summary>
	/// ProviderName
	/// </summary>
	public string ProviderName { get; set; } = string.Empty;

	/// <summary>
	/// ArticleId
	/// </summary>
	public int ArticleId { get; set; }

	/// <summary>
	/// ModelName
	/// </summary>
	public string ModelName { get; set; } = string.Empty;

	/// <summary>
	/// CreatedAt
	/// </summary>
	public DateTime? CreatedAt { get; set; }
}
