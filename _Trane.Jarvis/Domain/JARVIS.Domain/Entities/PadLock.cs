using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class PadLock : AssetDTO
{
	public string PadLockName { get; set; } = string.Empty;
	public string Code1 { get; set; } = string.Empty;
	public string Code2 { get; set; } = string.Empty;
	public string Code3 { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
}
