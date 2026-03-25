using Dapper;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Infrastructure.MSSQL;
using JARVIS.Shared.DTOs;
using System.Data;


namespace JARVIS.Infrastructure.Repositories
{
    /// <summary>
    /// EquipmentRepository
    /// </summary>
    public partial class EquipmentRepository : IEquipmentRepository
    {

        /// <summary>
        /// DataContext
        /// </summary>
        private readonly DataContext _dataContext;

        /// <summary>
        /// EquipmentRepository
        /// </summary>
        /// <param name="_context"></param>
        public EquipmentRepository(DataContext _context) { _dataContext = _context; }


        #region procedures


        #region asset

        /// <summary>
        /// spItemGetAll
        /// </summary>
        private const string proc_AssetInsert = "proc_AssetInsert";


        /// <summary>
        /// proc_AssetSetAssetId
        /// </summary>
        private const string proc_AssetSetAssetId = "proc_AssetSetAssetId";

        #endregion




        #region queries

        /// <summary>
        /// proc_EquipmentCellphoneGetAll
        /// </summary>
        private const string proc_EquipmentCellphoneGetAll = "proc_EquipmentCellphoneGetAll";

        /// <summary>
        /// proc_EquipmentMobileLineGetAll
        /// </summary>
        private const string proc_EquipmentMobileLineGetAll = "proc_EquipmentMobileLineGetAll";

        /// <summary>
        /// proc_EquipmentAccessoryGetAll
        /// </summary>
        private const string proc_EquipmentAccessoryGetAll = "proc_EquipmentAccessoryGetAll";

        /// <summary>
        /// proc_EquipmentComputerGetAll
        /// </summary>
        private const string proc_EquipmentComputerGetAll = "proc_EquipmentComputerGetAll";

        /// <summary>
        /// proc_EquipmentHandHeldsGetAll
        /// </summary>
        private const string proc_EquipmentHandHeldsGetAll = "proc_EquipmentHandHeldsGetAll";

        /// <summary>
        /// proc_EquipmentServiceAccountGetAll
        /// </summary>
        private const string proc_EquipmentServiceAccountGetAll = "proc_EquipmentServiceAccountGetAll";

        /// <summary>
        /// proc_EquipmentOtherDeviceGetAll
        /// </summary>
        private const string proc_EquipmentOtherDeviceGetAll = "proc_EquipmentOtherDeviceGetAll";


        #endregion


        #region inserts

        /// <summary>
        /// proc_EquipmentCellphoneInsert
        /// </summary>
        private const string proc_EquipmentCellphoneInsert = "proc_EquipmentCellphoneInsert";

        /// <summary>
        /// proc_EquipmentMobileLineInsert
        /// </summary>
        private const string proc_EquipmentMobileLineInsert = "proc_EquipmentMobileLineInsert";

        /// <summary>
        /// proc_EquipmentAccessoryInsert
        /// </summary>
        private const string proc_EquipmentAccessoryInsert = "proc_EquipmentAccessoryInsert";

        /// <summary>
        /// proc_EquipmentComputerInsert
        /// </summary>
        private const string proc_EquipmentComputerInsert = "proc_EquipmentComputerInsert";


        /// <summary>
        /// proc_EquipmentHandHeldsInsert
        /// </summary>
        private const string proc_EquipmentHandHeldsInsert = "proc_EquipmentHandHeldsInsert";

        /// <summary>
        /// proc_EquipmentServiceAccountInsert
        /// </summary>
        private const string proc_EquipmentServiceAccountInsert = "proc_EquipmentServiceAccountInsert";

        /// <summary>
        /// proc_EquipmentOtherDeviceInsert
        /// </summary>
        private const string proc_EquipmentOtherDeviceInsert = "proc_EquipmentOtherDeviceInsert";

        #endregion


        #region updates
        /// <summary>
        /// proc_EquipmentCellphoneUpdate
        /// </summary>
        private const string proc_EquipmentCellphoneUpdate = "proc_EquipmentCellphoneUpdate";

        /// <summary>
        /// proc_EquipmentMobileLineUpdate
        /// </summary>
        private const string proc_EquipmentMobileLineUpdate = "proc_EquipmentMobileLineUpdate";

        /// <summary>
        /// proc_EquipmentAccessoryUpdate
        /// </summary>
        private const string proc_EquipmentAccessoryUpdate = "proc_EquipmentAccessoryUpdate";

        /// <summary>
        /// proc_EquipmentComputerUpdate
        /// </summary>
        private const string proc_EquipmentComputerUpdate = "proc_EquipmentComputerUpdate";

        /// <summary>
        /// proc_EquipmentHandHeldsUpdate
        /// </summary>
        private const string proc_EquipmentHandHeldsUpdate = "proc_EquipmentHandHeldsUpdate";

        /// <summary>
        /// proc_EquipmentServiceAccountUpdate
        /// </summary>
        private const string proc_EquipmentServiceAccountUpdate = "proc_EquipmentServiceAccountUpdate";

        /// <summary>
        /// proc_EquipmentOtherDeviceUpdate
        /// </summary>
        private const string proc_EquipmentOtherDeviceUpdate = "proc_EquipmentOtherDeviceUpdate";

        #endregion


        #region deletes


        /// <summary>
        /// proc_EquipmentCellphoneDelete
        /// </summary>
        private const string proc_EquipmentCellphoneDelete = "proc_EquipmentCellphoneDelete";

        /// <summary>
        /// proc_EquipmentMobileLineDelete
        /// </summary>
        private const string proc_EquipmentMobileLineDelete = "proc_EquipmentMobileLineDelete";

        /// <summary>
        /// proc_EquipmentAccessoryDelete
        /// </summary>
        private const string proc_EquipmentAccessoryDelete = "proc_EquipmentAccessoryDelete";

        /// <summary>
        /// proc_EquipmentComputerDelete
        /// </summary>
        private const string proc_EquipmentComputerDelete = "proc_EquipmentComputerDelete";

        /// <summary>
        /// proc_EquipmentDeviceHandHeldsDelete
        /// </summary>
        private const string proc_EquipmentDeviceHandHeldsDelete = "proc_EquipmentDeviceHandHeldsDelete";

        /// <summary>
        /// proc_EquipmentServiceAccountDelete
        /// </summary>
        private const string proc_EquipmentServiceAccountDelete = "proc_EquipmentServiceAccountDelete";

        /// <summary>
        /// proc_EquipmentOtherDeviceDelete
        /// </summary>
        private const string proc_EquipmentOtherDeviceDelete = "proc_EquipmentOtherDeviceDelete";



        #endregion






        #endregion



        #region asset



        /// <summary>
        /// GetInventoryListAsync
        /// </summary>
        /// <param name="categoryName"></param>
        /// <returns></returns>
        public async Task<List<InventoryDTO>> GetInventoryListAsync(string categoryName)
        {
            const string proc_AssetTypeGetAll = "proc_AssetTypeGetAll"; // Nombre del procedimiento almacenado
            var inventoryList = await _dataContext.QueryAsync<InventoryDTO>(proc_AssetTypeGetAll, new { CategoryName = categoryName });
            return inventoryList.AsList();
        }


        /// <summary>
        /// GetNextConsecutiveIdAsync
        /// </summary>
        /// <param name="createdAt"></param>
        /// <param name="assetTypeId"></param>
        /// <param name="assetStatus"></param>
        /// <returns></returns>
        public async Task<int> GetNextConsecutiveIdAsync(DateTime createdAt, int assetTypeId, string assetStatus)
        {
            var parameters = new
            {
                CreatedAt = createdAt,
                AssetTypeId = assetTypeId,
                AssetStatus = assetStatus
            };

            var nextId = await _dataContext.QuerySingleAsync<int>(proc_AssetInsert, parameters);
            return nextId;
        }

        /// <summary>
        /// SaveAssetIdAsync
        /// </summary>
        /// <param name="assetId"></param>
        /// <returns></returns>
        public async Task SaveAssetIdAsync(int consecutiveId, string assetId)
        {
            await _dataContext.ExecuteAsync(proc_AssetSetAssetId, new { ConsecutiveId = consecutiveId, AssetId = assetId });
        }


        #endregion


        #region queries

        /// <summary>
        /// GetCellphonesAsync
        /// </summary>
        /// <returns></returns>
        public async Task<List<CellphoneDTO>> GetCellphonesAsync()
		{
			var submissions = await _dataContext.QueryAsync<CellphoneDTO>(proc_EquipmentCellphoneGetAll);
			return submissions.AsList();
		}

		/// <summary>
		/// GetMobileLineAsync
		/// </summary>
		/// <returns></returns>
		public async Task<List<MobileLineResponseDTO>> GetMobileLinesAsync()
		{
			var scanners = await _dataContext.QueryAsync<MobileLineResponseDTO>(proc_EquipmentMobileLineGetAll);
			return scanners.AsList();
		}

        /// <summary>
        /// GetAccesoryAsync
        /// </summary>
        /// <param name="categoryName"></param>
        /// <returns></returns>
        public async Task<List<AccessoryResponseDTO>> GetAccesoryAsync()
        {
            var accesoryList = await _dataContext.QueryAsync<AccessoryResponseDTO>(proc_EquipmentAccessoryGetAll);
            return accesoryList.AsList();
        }

        /// <summary>
        /// GetComputerAsync
        /// </summary>
        /// <param name="categoryName"></param>
        /// <returns></returns>
        public async Task<List<ComputerDTO>> GetComputerAsync()
        {
            var accesoryList = await _dataContext.QueryAsync<ComputerDTO>(proc_EquipmentComputerGetAll);
            return accesoryList.AsList();
        }

		/// <summary>
		/// GetHandHeldsAsync
		/// </summary>
		/// <returns></returns>
		public async Task<List<HandHeldsResponseDTO>> GetHandHeldsAsync()
		{
			var scanners = await _dataContext.QueryAsync<HandHeldsResponseDTO>(proc_EquipmentHandHeldsGetAll);
			return scanners.AsList();
		}

        /// <summary>
        /// GetServiceAccountsAsync
        /// </summary>
        /// <returns></returns>
        public async Task<List<ServiceAccountDTO>> GetServiceAccountsAsync()
        {
            var accounts = await _dataContext.QueryAsync<ServiceAccountDTO>(proc_EquipmentServiceAccountGetAll);
            return accounts.AsList();
        }

        /// <summary>
        /// GetOtherDeviceAsync
        /// </summary>
        /// <returns></returns>
        public async Task<List<OtherDeviceResponseDTO>> GetOtherDeviceAsync()
		{
			var query = await _dataContext.QueryAsync<OtherDeviceResponseDTO>(proc_EquipmentOtherDeviceGetAll);
			return query.AsList();
		}


        #endregion

        #region inserts

        /// <summary>
        /// CellphoneInsertAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task CellphoneInsertAsync(Cellphone entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.BrandName,
                entity.ModelName,
                entity.Capacity,
                entity.SerialNumber,
                entity.Imei,
                entity.WarrantyEndDate,
                entity.Comments,
                entity.CreatedAt
            };
            await _dataContext.ExecuteAsync(proc_EquipmentCellphoneInsert, parameters);
        }

        /// <summary>
        /// MobileLineInsertAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task MobileLineInsertAsync(MobileLine entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.LineNumber,
                entity.SIM,
                entity.StartDate,
                entity.EndDate,
                entity.CarrierName,
                entity.Plans,
                entity.MonthlyRent,
                entity.Comments,
                entity.StatusName,
                entity.CreatedAt
            };
            await _dataContext.ExecuteAsync(proc_EquipmentMobileLineInsert, parameters);
            
        }

        /// <summary>
        /// AccessoryInsertAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task AccessoryInsertAsync(Accessory entity)
		{
			var parameters = new
			{
				entity.AssetId,
				entity.InvoiceNumber,
				entity.InvoiceDate,
				entity.AccessorySerialNumber,
				entity.BrandName,
				entity.ProviderName,
				entity.ArticleId,
				entity.ModelName,
				entity.Cpo,
				entity.CpoRitm,
				entity.RemissionRitm,
				entity.RITMReceivedDate,
				entity.CreatedAt
			};
			var query = await _dataContext.ExecuteAsync(proc_EquipmentAccessoryInsert, parameters);
		}

        /// <summary>
        /// ComputerInsertAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task ComputerInsertAsync(Computer entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.SerialNumber,
                entity.PcTypeName,
                entity.ModelName,
                entity.Ip,
                entity.OuName,
                entity.PlantId,
                entity.AreaId,
                entity.StationName,
                entity.PatchPanelName,
                entity.NodeName,
                entity.SwitchName,
                entity.PortName,
                entity.Comments,
                entity.EnforcementOT,
                entity.Apps,
                entity.CreatedAt
            };
            await _dataContext.ExecuteAsync(proc_EquipmentComputerInsert, parameters);
        }

        /// <summary>
        /// HandHeldsInsertAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task HandHeldsInsertAsync(HandHeld entity)
		{
			var parameters = new
			{
				entity.AssetId,
				entity.DeviceName,
				entity.StatusName,
				entity.ModelName,
				entity.HandHeldSerialNumber,
				entity.PlantId,
				entity.AreaId,
				entity.Soti,
				entity.CreatedAt
			};

			await _dataContext.ExecuteAsync(proc_EquipmentHandHeldsInsert, parameters);
		}

        /// <summary>
        /// ServiceAccountInsertAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
		public async Task ServiceAccountInsertAsync(ServiceAccount entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.Title,
                entity.Owner,
                entity.LastPassword,
                entity.PlantId,
                entity.Quantity,
                entity.CreatedAt
            };

            await _dataContext.ExecuteAsync(proc_EquipmentServiceAccountInsert, parameters);
        }

        /// <summary>
        /// OtherDeviceInsertAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task OtherDeviceInsertAsync(OtherDevice entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.OtherDeviceName,
                entity.SwitchName,
                entity.PatchPanelName,
                entity.NodeName,
                entity.PortName,
                entity.PlantId,
                entity.IdfName,
                entity.VlanName,
                entity.CreatedAt
            };
            var query = await _dataContext.ExecuteAsync(proc_EquipmentOtherDeviceInsert, parameters);
        }


        #endregion

        #region updates


        /// <summary>
        /// CellphoneUpdateAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task CellphoneUpdateAsync(Cellphone entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.BrandName,
                entity.ModelName,
                entity.Capacity,
                entity.SerialNumber,
                entity.Imei,
                entity.WarrantyEndDate,
                entity.Comments,
                entity.CreatedAt
            };
            await _dataContext.ExecuteAsync(proc_EquipmentCellphoneUpdate, parameters);
        }

        /// <summary>
        /// MobileLineUpdateAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task MobileLineUpdateAsync(MobileLine entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.LineNumber,
                entity.SIM,
                entity.StartDate,
                entity.EndDate,
                entity.CarrierName,
                entity.Plans,
                entity.MonthlyRent,
                entity.Comments,
                entity.StatusName,
                entity.CreatedAt
            };
            await _dataContext.ExecuteAsync(proc_EquipmentMobileLineUpdate, parameters);
        }

        /// <summary>
        /// AccessoryUpdateAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task AccessoryUpdateAsync(Accessory entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.InvoiceNumber,
                entity.InvoiceDate,
                entity.AccessorySerialNumber,
                entity.BrandName,
                entity.ProviderName,
                entity.ArticleId,
                entity.ModelName,
                entity.Cpo,
                entity.CpoRitm,
                entity.RemissionRitm,
                entity.RITMReceivedDate,
                entity.CreatedAt
            };
            var query = await _dataContext.ExecuteAsync(proc_EquipmentAccessoryUpdate, parameters);
        }

        /// <summary>
        /// ComputerUpdateAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task ComputerUpdateAsync(Computer entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.SerialNumber,
                entity.PcTypeName,
                entity.ModelName,
                entity.Ip,
                entity.OuName,
                entity.PlantId,
                entity.AreaId,
                entity.StationName,
                entity.PatchPanelName,
                entity.NodeName,
                entity.SwitchName,
                entity.PortName,
                entity.Comments,
                entity.EnforcementOT,
                entity.Apps,
                entity.CreatedAt
            };
            await _dataContext.ExecuteAsync(proc_EquipmentComputerUpdate, parameters);
        }

        /// <summary>
        /// HandHeldsUpdateAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task HandHeldsUpdateAsync(HandHeld entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.DeviceName,
                entity.StatusName,
                entity.ModelName,
                entity.HandHeldSerialNumber,
                entity.PlantId,
                entity.AreaId,
                entity.Soti,
                entity.CreatedAt
            };

            await _dataContext.ExecuteAsync(proc_EquipmentHandHeldsUpdate, parameters);
        }

        /// <summary>
        /// ServiceAccountUpdateAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
		public async Task ServiceAccountUpdateAsync(ServiceAccount entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.Title,
                entity.Owner,
                entity.LastPassword,
                entity.PlantId,
                entity.Quantity,
                entity.CreatedAt
            };

            await _dataContext.ExecuteAsync(proc_EquipmentServiceAccountUpdate, parameters);
        }

        /// <summary>
        /// OtherDeviceUpdateAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task OtherDeviceUpdateAsync(OtherDevice entity)
        {
            var parameters = new
            {
                entity.AssetId,
                entity.OtherDeviceName,
                entity.SwitchName,
                entity.PatchPanelName,
                entity.NodeName,
                entity.PortName,
                entity.PlantId,
                entity.IdfName,
                entity.VlanName,
                entity.CreatedAt
            };
            var query = await _dataContext.ExecuteAsync(proc_EquipmentOtherDeviceUpdate, parameters);
        }


        #endregion


        #region deletes

        public async Task CellphoneDeleteAsync(string id)
        {
            var entityToDelete = new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow
            };

            await _dataContext.ExecuteAsync(
                "UPDATE Cellphone SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
                entityToDelete,
                commandType: CommandType.Text
            );
        }

        public async Task MobileLineDeleteAsync(string id)
        {
            var entityToDelete = new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow
            };

            await _dataContext.ExecuteAsync(
                "UPDATE MobileLine SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
                entityToDelete,
                commandType: CommandType.Text
            );
        }

        public async Task AccessoryDeleteAsync(string id)
        {
            var entityToDelete = new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow
            };

            await _dataContext.ExecuteAsync(
                "UPDATE Accessory SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
                entityToDelete,
                commandType: CommandType.Text
            );
        }

        public async Task ComputerDeleteAsync(string id)
        {
            var entityToDelete = new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow
            };

            await _dataContext.ExecuteAsync(
                "UPDATE Computer SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
                entityToDelete,
                commandType: CommandType.Text
            );
        }

        public async Task HandHeldsDeleteAsync(string id)
        {
            var entityToDelete = new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow
            };

            await _dataContext.ExecuteAsync(
                "UPDATE HandHeld SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
                entityToDelete,
                commandType: CommandType.Text
            );
        }

        public async Task ServiceAccountDeleteAsync(string id)
        {
            var entityToDelete = new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow
            };

            await _dataContext.ExecuteAsync(
                "UPDATE ServiceAccount SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
                entityToDelete,
                commandType: CommandType.Text
            );
        }

        public async Task OtherDeviceDeleteAsync(string id)
        {
            var entityToDelete = new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow
            };

            await _dataContext.ExecuteAsync(
                "UPDATE OtherDevice SET DeletedAt = @DeletedAt WHERE AssetId = @Id",
                entityToDelete,
                commandType: CommandType.Text
            );
        }



        #endregion
    }
}