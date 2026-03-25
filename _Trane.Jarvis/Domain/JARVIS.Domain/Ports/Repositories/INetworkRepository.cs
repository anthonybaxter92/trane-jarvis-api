using JARVIS.Domain.Entities;
using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Ports.Repositories;

/// <summary>
/// IItemRepository
/// </summary>
public interface INetworkRepository
{

    Task<List<PadLockResponseDTO>> GetPadLockAsync();
    Task<List<PrinterResponseDTO>> GetPrinterAsync();
    Task<List<ScannerResponseDTO>> GetScannersAsync();
    Task<List<SwitchResponseDTO>> GetSwitchAsync();
    Task<List<UpsResponseDTO>> GetUpsAsync();
    Task<List<VlanResponseDTO>> GetVlanAsync();
    Task<List<AccessPointResponseDTO>> GetAccessPointAsync();
    Task<List<KronosResponseDTO>> GetKronosAsync();
    Task<List<IdfResponseDTO>> GetIdfAsync();
    Task<List<OTDeviceResponseDTO>> GetOTDeviceAsync();
    Task<List<CCTvResponseDTO>> GetCCTvAsync();
    Task<List<PatchPanelResponseDTO>> GetPatchPanelAsync();

    Task PadLockInsertAsync(PadLock entity);
    Task PrinterInsertAsync(Printer entity);
    Task ScannerInsertAsync(Scanner entity);
    Task UpsInsertAsync(Ups entity);
    Task VlanInsertAsync(Vlan entity);
    Task AccessPointInsertAsync(AccessPoint entity);
    Task KronosInsertAsync(Kronos entity);
    Task OTDeviceInsertAsync(OTDevice entity);
    Task CctvInsertAsync(Cctv entity);



    Task PadLockUpdateAsync(PadLock entity);
    Task PrinterUpdateAsync(Printer entity);
    Task ScannerUpdateAsync(Scanner entity);
    Task UpsUpdateAsync(Ups entity);
    Task VlanUpdateAsync(Vlan entity);
    Task AccessPointUpdateAsync(AccessPoint entity);
    Task KronosUpdateAsync(Kronos entity);
    Task OTDeviceUpdateAsync(OTDevice entity);
    Task CctvUpdateAsync(Cctv entity);


    Task PadLockDeleteAsync(string id);
    Task PrinterDeleteAsync(string id);
    Task ScannerDeleteAsync(string id);
    Task UpsDeleteAsync(string id);
    Task VlanDeleteAsync(string id);
    Task AccessPointDeleteAsync(string id);
    Task KronosDeleteAsync(string id);
    Task OTDeviceDeleteAsync(string id);
    Task CctvDeleteAsync(string id);

    Task AssetPortDeleteAndInsertAsync(AssetPort assetPort);
    Task AssetNodeDeleteAndInsertAsync(AssetNode assetNode);
	Task AssetPortDeleteAsync(string id);
	Task AssetNodeDeleteAsync(string id);
}
