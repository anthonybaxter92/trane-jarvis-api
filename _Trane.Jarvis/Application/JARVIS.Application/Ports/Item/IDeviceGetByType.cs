using JARVIS.Domain.Entities;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Items;

namespace JARVIS.Application.Ports;

public interface IDeviceGetByType
{
	/// <summary>
	/// GetItems
	/// </summary>
	/// <returns></returns>
	Task<ResponseT<ItemListResponse>> Execute(AssetTypeEnum? itemType);

	/// <summary>
	/// Delete
	/// </summary>
	/// <returns></returns>
	Task<ResponseT<ItemListResponse>> Delete(AssetTypeEnum? itemType, int id);
}
	