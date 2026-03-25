using JARVIS.Application.Ports;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases
{
    /// <summary>
    /// RetrieveInventoryUseCase
    /// </summary>
    public class InventoryGetByTypeUseCase : IInventoryGetByType
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerService _logger;

        public InventoryGetByTypeUseCase(ILoggerService logger, IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="assetCategory"></param>
        /// <returns></returns>
        public async Task<ResponseList<DeviceResponseDTO>> Execute(AssetCategoryEnum assetCategory)
        {
            ResponseList<DeviceResponseDTO> response = new();
            try
            {

                string categoryName = assetCategory switch
                {
                    AssetCategoryEnum.Equipment => "Equipos",
                    AssetCategoryEnum.Networks => "Redes",
                    _ => throw new ArgumentOutOfRangeException(nameof(assetCategory), "Categoría no válida")
                };

                // Obtener la lista de dispositivos desde el repositorio
                List<InventoryDTO> inventoryList = await _unitOfWork.EquipmentRepository.GetInventoryListAsync(categoryName);

                // Filtrar solo los valores que existen en DeviceTypeEnum
                var validDevices = inventoryList
                    .Where(inv => Enum.IsDefined(typeof(AssetTypeEnum), inv.AssetTypeId))
                    .Select(inv => new DeviceResponseDTO
                    {
                        ItemType = (AssetTypeEnum)inv.AssetTypeId,
                        ItemName = inv.AssetTypeName
                    })
                    .ToList();

                response.update(StatusCodes.Status200OK, "Success", validDevices);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving devices: {ex.Message}", ex);
                response.update(StatusCodes.Status500, $"Server error: {ex.Message}", new());
            }

            return response;
        }
    }

}
