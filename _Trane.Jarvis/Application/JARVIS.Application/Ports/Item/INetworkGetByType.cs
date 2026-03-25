using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Items;

namespace JARVIS.Application.Ports;

public interface INetworkGetByType
{
	/// <summary>
	/// Execute
	/// </summary>
	/// <returns></returns>
	Task<ResponseT<ItemListResponse>> Execute(AssetTypeEnum? itemType);
}
