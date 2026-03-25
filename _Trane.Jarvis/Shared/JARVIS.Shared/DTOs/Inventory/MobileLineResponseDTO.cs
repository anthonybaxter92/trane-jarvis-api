namespace JARVIS.Shared.DTOs;

public class MobileLineResponseDTO : AssetDTO
{
	
	public string LineNumber { get; set; }

	public string SIM { get; set; } = string.Empty;

	public DateTime StartDate { get; set; }

	public DateTime EndDate { get; set; }

	public string CarrierName { get; set; } = string.Empty;

	public string Plans { get; set; } = string.Empty;

	public decimal MonthlyRent { get; set; }

	public string Comments { get; set; } = string.Empty;

	public string StatusName { get; set; } = "Depot";
}
