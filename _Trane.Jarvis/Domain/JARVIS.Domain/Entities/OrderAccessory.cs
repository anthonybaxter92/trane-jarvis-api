namespace JARVIS.Domain.Entities;

/// <summary>
/// OrderAccessory
/// </summary>
public class OrderAccessory
{
	public int OrderId { get; set; }
    public string Applicant { get; set; }
    public string ApplicantUser { get; set; } = string.Empty;
	public DateTime DateRequested { get; set; }
	public string Ritm { get; set; } = string.Empty;
	public string RequestCoupa { get; set; } = string.Empty;
	public string ProviderName { get; set; } = string.Empty;
	public int ArticleId { get; set; }
	public int Quantity { get; set; }
	public decimal UnitCost { get; set; }
	public decimal TotalCost { get; set; }
	public string Comments { get; set; } = string.Empty;
	public string Cpo { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; } 

}


