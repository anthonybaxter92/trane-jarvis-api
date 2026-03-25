using JARVIS.Domain.Entities;

namespace JARVIS.Application.Helpers;

/// <summary>
/// AssetHelper
/// </summary>
public class AssetHelper
{
	/// <summary>
	/// BuildAssetNodes
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="request"></param>
	/// <param name="assetId"></param>
	/// <returns></returns>
	public static AssetNode BuildAssetNodes<T>(T request, string assetId) where T : class
	{
		return new AssetNode
		{
			PatchPanelId = request?.GetType().GetProperty("PatchPanelId")?.GetValue(request)?.ToString()!,
			NodeName = request?.GetType().GetProperty("NodeName")?.GetValue(request)?.ToString()!,
			ChildAssetId = assetId
		};
	}

	/// <summary>
	/// BuildAssetPorts
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="request"></param>
	/// <param name="assetId"></param>
	/// <returns></returns>
	public static AssetPort BuildAssetPorts<T>(T request, string assetId) where T : class
	{
		return new AssetPort
		{
			SwitchId = request?.GetType().GetProperty("SwitchId")?.GetValue(request)?.ToString()!,
			PortName = request?.GetType().GetProperty("PortName")?.GetValue(request)?.ToString()!,
			ChildAssetId = assetId
		};
	}
}



