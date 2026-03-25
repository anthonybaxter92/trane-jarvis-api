using JARVIS.Domain.Entities;
using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Domain.Ports.Repositories
{
    public interface IEquipmentRepository
    {

		#region asset


		/// <summary>
		/// GetNextConsecutiveIdAsync
		/// </summary>
		/// <param name="createdAt"></param>
		/// <param name="assetTypeId"></param>
		/// <param name="assetStatus"></param>
		/// <returns></returns>
		Task<int> GetNextConsecutiveIdAsync(DateTime createdAt, int assetTypeId, string assetStatus);

        /// <summary>
        /// SaveAssetIdAsync
        /// </summary>
        /// <param name="assetId"></param>
        /// <returns></returns>
        Task SaveAssetIdAsync(int consecutiveId, string assetId);

        /// <summary>
        /// Get Inventory list of Device
        /// </summary>
        /// <params>categoryName</params>
        /// <returns></returns>
        Task<List<InventoryDTO>> GetInventoryListAsync(string categoryName);



        #endregion




        #region Queries

        Task<List<CellphoneDTO>> GetCellphonesAsync();
        Task<List<MobileLineResponseDTO>> GetMobileLinesAsync();
        Task<List<AccessoryResponseDTO>> GetAccesoryAsync();
        Task<List<ComputerDTO>> GetComputerAsync();
        Task<List<HandHeldsResponseDTO>> GetHandHeldsAsync();
        Task<List<ServiceAccountDTO>> GetServiceAccountsAsync();
        Task<List<OtherDeviceResponseDTO>> GetOtherDeviceAsync();

        #endregion

        #region Inserts

        Task CellphoneInsertAsync(Cellphone entity);
        Task MobileLineInsertAsync(MobileLine entity);
        Task AccessoryInsertAsync(Accessory entity);
        Task ComputerInsertAsync(Computer entity);
        Task HandHeldsInsertAsync(HandHeld entity);
        Task ServiceAccountInsertAsync(ServiceAccount entity);
        Task OtherDeviceInsertAsync(OtherDevice entity);

        #endregion

        #region Updates

        Task CellphoneUpdateAsync(Cellphone entity);
        Task MobileLineUpdateAsync(MobileLine entity);
        Task AccessoryUpdateAsync(Accessory entity);
        Task ComputerUpdateAsync(Computer entity);
        Task HandHeldsUpdateAsync(HandHeld entity);
        Task ServiceAccountUpdateAsync(ServiceAccount entity);
        Task OtherDeviceUpdateAsync(OtherDevice entity);

        #endregion

        #region Deletes

        Task CellphoneDeleteAsync(string id);
        Task MobileLineDeleteAsync(string id);
        Task AccessoryDeleteAsync(string id);
        Task ComputerDeleteAsync(string id);
        Task HandHeldsDeleteAsync(string id);
        Task ServiceAccountDeleteAsync(string id);
        Task OtherDeviceDeleteAsync(string id);

        #endregion


    }
}
