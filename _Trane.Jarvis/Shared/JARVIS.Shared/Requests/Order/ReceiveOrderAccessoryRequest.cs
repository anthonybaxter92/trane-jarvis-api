using JARVIS.Shared.DTOs;

namespace JARVIS.Shared.Requests;

	public class ReceiveOrderAccessoryRequest
{
    public List<AccessoryDTO> Accessories { get; set; }
    public string UserSession { get; set; }
}
