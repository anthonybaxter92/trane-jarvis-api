using JARVIS.Domain.Ports.Repositories;
using JARVIS.Infrastructure.MSSQL;
using Dapper;
using JARVIS.Shared.DTOs;
using JARVIS.Domain.Entities;
using static Dapper.SqlMapper;
using System.Data;

namespace JARVIS.Infrastructure.Repositories;
/// <summary>
/// NetworkRepository
/// </summary>
public partial class NetworkRepository : INetworkRepository
{

    /// <summary>
    /// DataContext
    /// </summary>
    private readonly DataContext _dataContext;

    /// <summary>
    /// NetworkRepository
    /// </summary>
    /// <param name="_context"></param>
    public NetworkRepository(DataContext _context) { _dataContext = _context; }



    #region procedures

    #region queries
    /// <summary>
    /// proc_NetworkPadLockGetAll
    /// </summary>
    private const string proc_NetworkPadLockGetAll = "proc_NetworkPadLockGetAll";

    /// <summary>
    /// proc_NetworkPrinterGetAll
    /// </summary>
    private const string proc_NetworkPrinterGetAll = "proc_NetworkPrinterGetAll";

    /// <summary>
    /// proc_NetworkScannerGetAll
    /// </summary>
    private const string proc_NetworkScannerGetAll = "proc_NetworkScannerGetAll";

    /// <summary>
    /// proc_NetworkSwitchGetAll
    /// </summary>
    private const string proc_NetworkSwitchGetAll = "proc_NetworkSwitchGetAll";

    /// <summary>
    /// proc_NetworkUpsGetAll
    /// </summary>
    private const string proc_NetworkUpsGetAll = "proc_NetworkUpsGetAll";

    /// <summary>
    /// proc_NetworkVlanGetAll
    /// </summary>
    private const string proc_NetworkVlanGetAll = "proc_NetworkVlanGetAll";

    /// <summary>
    /// proc_NetworkAccessPointGetAll
    /// </summary>
    private const string proc_NetworkAccessPointGetAll = "proc_NetworkAccessPointGetAll";

    /// <summary>
    /// proc_NetworkKronosoGetAll
    /// </summary>
    private const string proc_NetworkKronosGetAll = "proc_NetworkKronosGetAll";

    /// <summary>
    /// proc_NetworkKronosoGetAll
    /// </summary>
    private const string proc_NetworkIdfGetAll = "proc_NetworkIdfGetAll";

    /// <summary>
    /// proc_NetworkOTDeviceGetAll
    /// </summary>
    private const string proc_NetworkOTDeviceGetAll = "proc_NetworkOTDeviceGetAll";

    /// <summary>
    /// proc_NetworkCCTvGetAll
    /// </summary>
    private const string proc_NetworkCCTvGetAll = "proc_NetworkCCTvGetAll";

    /// <summary>
    /// proc_NetworkPatchPanelGetAll
    /// </summary>
    private const string proc_NetworkPatchPanelGetAll = "proc_NetworkPatchPanelGetAll";
    #endregion


    #region inserts

    /// <summary>
    /// proc_NetworkPadLockInsert
    /// </summary>
    private const string proc_NetworkPadLockInsert = "proc_NetworkPadLockInsert";

    /// <summary>
    /// proc_NetworkPrinterInsert
    /// </summary>
    private const string proc_NetworkPrinterInsert = "proc_NetworkPrinterInsert";

    /// <summary>
    /// proc_NetworkScannerInsert
    /// </summary>
    private const string proc_NetworkScannerInsert = "proc_NetworkScannerInsert";

    /// <summary>
    /// proc_NetworkSwitchInsert
    /// </summary>
    private const string proc_NetworkSwitchInsert = "proc_NetworkSwitchInsert";

    /// <summary>
    /// proc_NetworkUpsInsert
    /// </summary>
    private const string proc_NetworkUpsInsert = "proc_NetworkUpsInsert";

    /// <summary>
    /// proc_NetworkVlanInsert
    /// </summary>
    private const string proc_NetworkVlanInsert = "proc_NetworkVlanInsert";

    /// <summary>
    /// proc_NetworkAccessPointInsert
    /// </summary>
    private const string proc_NetworkAccessPointInsert = "proc_NetworkAccessPointInsert";

    /// <summary>
    /// proc_NetworkKronosInsert
    /// </summary>
    private const string proc_NetworkKronosInsert = "proc_NetworkKronosInsert";

    /// <summary>
    /// proc_NetworkIdfInsert
    /// </summary>
    private const string proc_NetworkIdfInsert = "proc_NetworkIdfInsert";

    /// <summary>
    /// proc_NetworkOTDeviceInsert
    /// </summary>
    private const string proc_NetworkOTDeviceInsert = "proc_NetworkOTDeviceInsert";

    /// <summary>
    /// proc_NetworkCctvInsert
    /// </summary>
    private const string proc_NetworkCctvInsert = "proc_NetworkCctvInsert";

    /// <summary>
    /// proc_NetworkPatchPanelInsert
    /// </summary>
    private const string proc_NetworkPatchPanelInsert = "proc_NetworkPatchPanelInsert";




    #endregion

    #region updates
    /// <summary>
    /// proc_NetworkPadLockUpdate
    /// </summary>
    private const string proc_NetworkPadLockUpdate = "proc_NetworkPadLockUpdate";

    /// <summary>
    /// proc_NetworkPrinterUpdate
    /// </summary>
    private const string proc_NetworkPrinterUpdate = "proc_NetworkPrinterUpdate";

    /// <summary>
    /// proc_NetworkScannerUpdate
    /// </summary>
    private const string proc_NetworkScannerUpdate = "proc_NetworkScannerUpdate";

    /// <summary>
    /// proc_NetworkSwitchUpdate
    /// </summary>
    private const string proc_NetworkSwitchUpdate = "proc_NetworkSwitchUpdate";

    /// <summary>
    /// proc_NetworkUpsUpdate
    /// </summary>
    private const string proc_NetworkUpsUpdate = "proc_NetworkUpsUpdate";

    /// <summary>
    /// proc_NetworkVlanUpdate
    /// </summary>
    private const string proc_NetworkVlanUpdate = "proc_NetworkVlanUpdate";

    /// <summary>
    /// proc_NetworkAccessPointUpdate
    /// </summary>
    private const string proc_NetworkAccessPointUpdate = "proc_NetworkAccessPointUpdate";

    /// <summary>
    /// proc_NetworkKronosUpdate
    /// </summary>
    private const string proc_NetworkKronosUpdate = "proc_NetworkKronosUpdate";

    /// <summary>
    /// proc_NetworkIdfUpdate
    /// </summary>
    private const string proc_NetworkIdfUpdate = "proc_NetworkIdfUpdate";

    /// <summary>
    /// proc_NetworkOTDeviceUpdate
    /// </summary>
    private const string proc_NetworkOTDeviceUpdate = "proc_NetworkOTDeviceUpdate";

    /// <summary>
    /// proc_NetworkCctvUpdate
    /// </summary>
    private const string proc_NetworkCctvUpdate = "proc_NetworkCctvUpdate";

    /// <summary>
    /// proc_NetworkPatchPanelUpdate
    /// </summary>
    private const string proc_NetworkPatchPanelUpdate = "proc_NetworkPatchPanelUpdate";

    #endregion

    #region deletes
    /// <summary>
    /// proc_NetworkPadLockDelete
    /// </summary>
    private const string proc_NetworkPadLockDelete = "proc_NetworkPadLockDelete";

    /// <summary>
    /// proc_NetworkPrinterDelete
    /// </summary>
    private const string proc_NetworkPrinterDelete = "proc_NetworkPrinterDelete";

    /// <summary>
    /// proc_NetworkScannerDelete
    /// </summary>
    private const string proc_NetworkScannerDelete = "proc_NetworkScannerDelete";

    /// <summary>
    /// proc_NetworkSwitchDelete
    /// </summary>
    private const string proc_NetworkSwitchDelete = "proc_NetworkSwitchDelete";

    /// <summary>
    /// proc_NetworkUpsDelete
    /// </summary>
    private const string proc_NetworkUpsDelete = "proc_NetworkUpsDelete";

    /// <summary>
    /// proc_NetworkVlanDelete
    /// </summary>
    private const string proc_NetworkVlanDelete = "proc_NetworkVlanDelete";

    /// <summary>
    /// proc_NetworkAccessPointDelete
    /// </summary>
    private const string proc_NetworkAccessPointDelete = "proc_NetworkAccessPointDelete";

    /// <summary>
    /// proc_NetworkKronosDelete
    /// </summary>
    private const string proc_NetworkKronosDelete = "proc_NetworkKronosDelete";

    /// <summary>
    /// proc_NetworkIdfDelete
    /// </summary>
    private const string proc_NetworkIdfDelete = "proc_NetworkIdfDelete";

    /// <summary>
    /// proc_NetworkOTDeviceDelete
    /// </summary>
    private const string proc_NetworkOTDeviceDelete = "proc_NetworkOTDeviceDelete";

    /// <summary>
    /// proc_NetworkCCTvDelete
    /// </summary>
    private const string proc_NetworkCCTvDelete = "proc_NetworkCCTvDelete";

    /// <summary>
    /// proc_NetworkPatchPanelDelete
    /// </summary>
    private const string proc_NetworkPatchPanelDelete = "proc_NetworkPatchPanelDelete";

    #endregion
    #endregion

    #region queries
    /// <summary>
    /// GetPadLockAsync
    /// </summary>
    /// <returns></returns>
    public async Task<List<PadLockResponseDTO>> GetPadLockAsync()
	{
		var query = await _dataContext.QueryAsync<PadLockResponseDTO>(proc_NetworkPadLockGetAll);
		return query.AsList();
	}


    /// <summary>
    /// GetPrinterAsync
    /// </summary>
    /// <returns></returns>
    public async Task<List<PrinterResponseDTO>> GetPrinterAsync()
	{
		var query = await _dataContext.QueryAsync<PrinterResponseDTO>(proc_NetworkPrinterGetAll);
		return query.AsList();
	}




    /// <summary>
    /// GetScannerAsync
    /// </summary>
    /// <returns></returns>
    public async Task<List<ScannerResponseDTO>> GetScannersAsync()
    {
        var scanners = await _dataContext.QueryAsync<ScannerResponseDTO>(proc_NetworkScannerGetAll);
        return scanners.AsList();
    }

    /// <summary>
    /// GetSwitchAsync
    /// </summary>
    /// <returns></returns>
    public async Task<List<SwitchResponseDTO>> GetSwitchAsync()
	{
		var query = await _dataContext.QueryAsync<SwitchResponseDTO>(proc_NetworkSwitchGetAll);
		return query.ToList();
	}

	/// <summary>
	/// GetUpsAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<UpsResponseDTO>> GetUpsAsync()
	{
		var query = await _dataContext.QueryAsync<UpsResponseDTO>(proc_NetworkUpsGetAll);
		return query.AsList();
	}

	/// <summary>
	/// GetVlanAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<VlanResponseDTO>> GetVlanAsync()
	{
		var query = await _dataContext.QueryAsync<VlanResponseDTO>(proc_NetworkVlanGetAll);
		return query.AsList();
	}

	/// <summary>
	/// GetAccessPointAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<AccessPointResponseDTO>> GetAccessPointAsync()
	{
		var query = await _dataContext.QueryAsync<AccessPointResponseDTO>(proc_NetworkAccessPointGetAll);
		return query.AsList();
	}

	/// <summary>
	/// GetKronosAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<KronosResponseDTO>> GetKronosAsync()
	{
		var query = await _dataContext.QueryAsync<KronosResponseDTO>(proc_NetworkKronosGetAll);
		return query.AsList();
	}

	/// <summary>
	/// GetIdfAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<IdfResponseDTO>> GetIdfAsync()
	{
		var query = await _dataContext.QueryAsync<IdfResponseDTO>(proc_NetworkIdfGetAll);
		return query.AsList();
	}

	/// <summary>
	/// GetOTDeviceAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<OTDeviceResponseDTO>> GetOTDeviceAsync()
	{
		var query = await _dataContext.QueryAsync<OTDeviceResponseDTO>(proc_NetworkOTDeviceGetAll);
		return query.AsList();
	}

	/// <summary>
	/// GetCCTvAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<CCTvResponseDTO>> GetCCTvAsync()
	{
		var query = await _dataContext.QueryAsync<CCTvResponseDTO>(proc_NetworkCCTvGetAll);
		return query.AsList();
	}

	/// <summary>
	/// GetPatchPanelAsync
	/// </summary>
	/// <returns></returns>
	public async Task<List<PatchPanelResponseDTO>> GetPatchPanelAsync()
	{
		var query = await _dataContext.QueryAsync<PatchPanelResponseDTO>(proc_NetworkPatchPanelGetAll);
		return query.AsList();
	}
    #endregion

    #region inserts


    /// <summary>
    /// NetworkPadLockInsertAsync: regresa el PadLockId generado
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task PadLockInsertAsync(PadLock entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.PadLockName,
            entity.Code1,
            entity.Code2,
            entity.Code3,
            entity.IdfName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkPadLockInsert, parameters);
    }


    /// <summary>
    /// NetworkPrinterInsertAsync: regresa el PrinterId generado
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task PrinterInsertAsync(Printer entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.PlantId,
            entity.AreaId,
            entity.StationName,
            entity.BrandName,
            entity.ModelName,
            entity.SerialNumber,
            entity.NodeName,
            entity.IpAddress,
            entity.SwitchName,
            entity.PortName,
            entity.IdfName,
            entity.Dpi,
            entity.Cutter,
            entity.CUPS,
            entity.PrinterName,
            entity.ConComputerST,
            entity.Config,
            entity.Verify,
            entity.DateVerify,
            entity.Interface,
            entity.MaintenancePolicy,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkPrinterInsert, parameters);

    }

	/// <summary>
	/// ScannerInsertAsync: regresa el ScannerId generado
	/// </summary>
	/// <param name="entity"></param>
	/// <returns></returns>
	public async Task ScannerInsertAsync(Scanner entity)
    {

        var parameters = new
        {
            entity.AssetId,
            entity.PlantId,
            entity.AreaId,
            entity.OnVti,
            entity.StationName,
            entity.BrandName,
            entity.ModelName,
            entity.ScannerSerialNumber,
            entity.OnComputer,
            entity.ServiceTag,
            entity.Config,
            entity.CreatedAt

        };

        var query = await _dataContext.ExecuteAsync(proc_NetworkScannerInsert, parameters);

    }

    /// <summary>
    /// UpsInsertAsync
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task UpsInsertAsync(Ups entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.UpsTitle,
            entity.ModelName,
            entity.UpsSerialNumber,
            entity.IdfName,
            entity.Ip,
            entity.SwitchName,
            entity.PortName,
            entity.Coments,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkUpsInsert, parameters);
    }


    public async Task VlanInsertAsync(Vlan entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.VlanName,
            entity.IpScope,
            entity.AreaId,
            entity.FixedRange,
            entity.DynamicRange,
            entity.Mask,
            entity.Gateway,
            entity.CreatedAt
        };

        await _dataContext.QuerySingleAsync<int>(proc_NetworkVlanInsert, parameters);
    }



	/// <summary>
	/// AccessPointInsertAsync
	/// </summary>
	/// <param name="entity"></param>
	/// <returns></returns>
	public async Task AccessPointInsertAsync(AccessPoint entity)
	{
		var parameters = new
		{
			entity.AssetId,
			entity.AccessPointName,
			entity.PlantId,
			entity.Ip,
			entity.ModelName,
			entity.AccessPointSerialNumber,
			entity.MacAddress,
			entity.PatchPanelName,
			entity.NodeName,
			entity.SwitchName,
			entity.PortName,
			entity.IdfName
		};

		await _dataContext.ExecuteAsync(proc_NetworkAccessPointInsert, parameters);
	}

    public async Task KronosInsertAsync(Kronos entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.KronosTitle,
            entity.Ip,
            entity.PlantId,
            entity.AreaId,
            entity.PatchPanelName,
            entity.NodeName,
            entity.SwitchName,
            entity.PortName,
            entity.IdfName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkKronosInsert, parameters);
    }

    public async Task OTDeviceInsertAsync(OTDevice entity)
	{
		var parameters = new
		{
			entity.AssetId,
			entity.OTDeviceName,
			entity.SwitchName,
			entity.PatchPanelName,
			entity.NodeName,
            entity.PortName,
			entity.PlantId,
			entity.IdfName,
			entity.VlanName,
			entity.CreatedAt
		};

		await _dataContext.ExecuteAsync(proc_NetworkOTDeviceInsert, parameters);
	}

    /// <summary>
    /// CctvInsertAsync
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task CctvInsertAsync(Cctv entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.CctvName,
            entity.PatchPanelName,
            entity.NodeName,
            entity.SwitchName,
            entity.PortName,
            entity.IdfName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkCctvInsert, parameters);
    }



    #endregion

    #region updates
    /// <summary>
    /// NetworkPadLockUpdateAsync: actualiza el PadLockId
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task PadLockUpdateAsync(PadLock entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.PadLockName,
            entity.Code1,
            entity.Code2,
            entity.Code3,
            entity.IdfName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkPadLockUpdate, parameters);
    }

    /// <summary>
    /// NetworkPrinterUpdateAsync: actualiza el PrinterId
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task PrinterUpdateAsync(Printer entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.PlantId,
            entity.AreaId,
            entity.StationName,
            entity.BrandName,
            entity.ModelName,
            entity.SerialNumber,
            entity.NodeName,
            entity.IpAddress,
            entity.SwitchName,
            entity.PortName,
            entity.IdfName,
            entity.Dpi,
            entity.Cutter,
            entity.CUPS,
            entity.PrinterName,
            entity.ConComputerST,
            entity.Config,
            entity.Verify,
            entity.DateVerify,
            entity.Interface,
            entity.MaintenancePolicy,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkPrinterUpdate, parameters);
    }

    /// <summary>
    /// ScannerUpdateAsync: actualiza el ScannerId
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task ScannerUpdateAsync(Scanner entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.PlantId,
            entity.AreaId,
            entity.OnVti,
            entity.StationName,
            entity.BrandName,
            entity.ModelName,
            entity.ScannerSerialNumber,
            entity.OnComputer,
            entity.ServiceTag,
            entity.Config,
            entity.CreatedAt
        };

        var query = await _dataContext.ExecuteAsync(proc_NetworkScannerUpdate, parameters);
    }

    /// <summary>
    /// UpsUpdateAsync
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task UpsUpdateAsync(Ups entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.UpsTitle,
            entity.ModelName,
            entity.UpsSerialNumber,
            entity.IdfName,
            entity.Ip,
            entity.SwitchName,
            entity.PortName,
            entity.Coments,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkUpsUpdate, parameters);
    }

    public async Task VlanUpdateAsync(Vlan entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.VlanName,
            entity.IpScope,
            entity.AreaId,
            entity.FixedRange,
            entity.DynamicRange,
            entity.Mask,
            entity.Gateway,
            entity.DeletedAt,
            entity.CreatedAt
        };

        await _dataContext.QuerySingleAsync<int>(proc_NetworkVlanUpdate, parameters);
    }

    /// <summary>
    /// AccessPointUpdateAsync
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task AccessPointUpdateAsync(AccessPoint entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.AccessPointName,
            entity.PlantId,
            entity.Ip,
            entity.ModelName,
            entity.AccessPointSerialNumber,
            entity.MacAddress,
            entity.PatchPanelName,
            entity.NodeName,
            entity.SwitchName,
            entity.PortName,
            entity.IdfName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkAccessPointUpdate, parameters);
    }

    public async Task KronosUpdateAsync(Kronos entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.KronosTitle,
            entity.Ip,
            entity.PlantId,
            entity.AreaId,
            entity.PatchPanelName,
            entity.NodeName,
            entity.SwitchName,
            entity.PortName,
            entity.IdfName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkKronosUpdate, parameters);
    }

    public async Task OTDeviceUpdateAsync(OTDevice entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.OTDeviceName,
            entity.SwitchName,
            entity.PatchPanelName,
            entity.NodeName,
            entity.PortName,
            entity.PlantId,
            entity.IdfName,
            entity.VlanName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkOTDeviceUpdate, parameters);
    }

    /// <summary>
    /// CctvUpdateAsync
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public async Task CctvUpdateAsync(Cctv entity)
    {
        var parameters = new
        {
            entity.AssetId,
            entity.CctvName,
            entity.PatchPanelName,
            entity.NodeName,
            entity.SwitchName,
            entity.PortName,
            entity.IdfName,
            entity.CreatedAt
        };

        await _dataContext.ExecuteAsync(proc_NetworkCctvUpdate, parameters);
    }

    #endregion

    #region deletes
    public async Task PadLockDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE PadLock SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task PrinterDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE Printer SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task ScannerDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE Scanner SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task UpsDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE Ups SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task VlanDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE Vlan SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task AccessPointDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE AccessPoint SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task KronosDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE Kronos SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task OTDeviceDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE OTDevice SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }

    public async Task CctvDeleteAsync(string id)
    {
        var entityToDelete = new
        {
            Id = id,
            DeletedAt = DateTime.UtcNow
        };

        await _dataContext.ExecuteAsync(
            "UPDATE Cctv SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
            entityToDelete,
            commandType: CommandType.Text
        );
    }


    #endregion


    #region assets childs

    public async Task AssetPortDeleteAndInsertAsync(AssetPort assetPort)
    {
		// Eliminar el puerto existente relacionado con el ChildAssetId
		const string deleteQuery = "proc_AssetPortsDelete";
		await _dataContext.ExecuteAsync(deleteQuery,
            new { ChildAssetId = assetPort.ChildAssetId },
            commandType: CommandType.StoredProcedure
        );

		// actualizar estatus del puerto actual
		const string updateQuery = "proc_PortStatusUpdate";
		await _dataContext.ExecuteAsync(updateQuery,
			new { 
                assetPort.SwitchId,
				assetPort.PortName,
				PortStatus = "En Uso"
            },
			commandType: CommandType.StoredProcedure
		);

		// Insertar el nuevo puerto
		const string insertQuery = "proc_AssetPortsInsert";

        await _dataContext.ExecuteAsync(insertQuery, new
        {
            assetPort.SwitchId,
            ChildAssetId = assetPort.ChildAssetId,
            assetPort.PortName
        }, commandType: CommandType.StoredProcedure);
    }

    public async Task AssetNodeDeleteAndInsertAsync(AssetNode assetNode)
    {
		// Eliminar el nodo existente relacionado con el ChildAssetId
		const string deleteQuery = "proc_AssetNodesDelete";
		await _dataContext.ExecuteAsync(deleteQuery,
            new { ChildAssetId = assetNode.ChildAssetId },
            commandType: CommandType.StoredProcedure
        );

		// actualizar estatus del Nodo 
		const string updateQuery = "proc_NodeStatusUpdate";
		await _dataContext.ExecuteAsync(updateQuery,
			new
			{
				assetNode.PatchPanelId,
				assetNode.NodeName,
				NodeStatus = "En Uso"
			},
			commandType: CommandType.StoredProcedure
		);

		// Insertar el nuevo nodo
		const string insertQuery = "proc_AssetNodesInsert";

        await _dataContext.ExecuteAsync(insertQuery, new
        {
            assetNode.PatchPanelId,
            ChildAssetId = assetNode.ChildAssetId,
            assetNode.NodeName
        }, commandType: CommandType.StoredProcedure);
    }

	public async Task AssetPortDeleteAsync(string id)
	{
		// Eliminar el puerto existente relacionado con el ChildAssetId
		const string deleteQuery = "proc_AssetPortsDelete";
		await _dataContext.ExecuteAsync(deleteQuery,
			new { ChildAssetId = id },
			commandType: CommandType.StoredProcedure
		);
	}

	public async Task AssetNodeDeleteAsync(string id)
	{
		// Eliminar el nodo existente relacionado con el ChildAssetId
		const string deleteQuery = "proc_AssetNodesDelete";
		await _dataContext.ExecuteAsync(deleteQuery,
			new { ChildAssetId = id },
			commandType: CommandType.StoredProcedure
		);
	}

	#endregion


}
