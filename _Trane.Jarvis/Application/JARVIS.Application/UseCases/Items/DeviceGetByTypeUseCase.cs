using FluentValidation;
using JARVIS.Application.Ports;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Items;
using System.Diagnostics;
using System.Numerics;
using System.Reflection;

namespace JARVIS.Application.UseCases.Items;
/// <summary>
/// RetrieveItemsUseCase
/// </summary>
public class DeviceGetByTypeUseCase : IDeviceGetByType
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoggerService _logger;
    private readonly IValidator<AssetTypeEnum?> _validator; // Ajuste aquí para usar DeviceTypeEnum

    public DeviceGetByTypeUseCase(
        ILoggerService logger,
        IUnitOfWork unitOfWork,
        IValidator<AssetTypeEnum?> validator) // Ajuste aquí también
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _validator = validator;
    }

    public async Task<ResponseT<ItemListResponse>> Execute(AssetTypeEnum? itemType) // Ajuste aquí para usar DeviceTypeEnum
    {
        ResponseT<ItemListResponse> response = new();
        ItemListResponse dto = new();
        itemType ??= AssetTypeEnum.Cellphones;



        // Ejecuta la validación utilizando FluentValidation
        var validationResult = await _validator.ValidateAsync(itemType);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors); // Lanza error 400 automáticamente
        }

        try
        {
            List<object> items = new();


            if (itemType.HasValue)
            {
                switch (itemType.Value)
                {
                    case AssetTypeEnum.Cellphones:
                        List<CellphoneDTO> cellphones = await _unitOfWork.EquipmentRepository.GetCellphonesAsync();

                        items = cellphones.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
                        break;

					case AssetTypeEnum.MobileLines:
						List<MobileLineResponseDTO> mobileLine = await _unitOfWork.EquipmentRepository.GetMobileLinesAsync();
						// Mapeamos 
						items = mobileLine.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;

                    case AssetTypeEnum.Accessories:
                        List<AccessoryResponseDTO> accessories = await _unitOfWork.EquipmentRepository.GetAccesoryAsync();
                        // Mapeamos 
                        items = accessories.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
                        break;

                    case AssetTypeEnum.Computers:
                        List<ComputerDTO> computers = await _unitOfWork.EquipmentRepository.GetComputerAsync();
                        // Mapeamos 
                        items = computers.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
                        break;

                    case AssetTypeEnum.Handhelds:
						List<HandHeldsResponseDTO> handHelds = await _unitOfWork.EquipmentRepository.GetHandHeldsAsync();

						// Mapeamos 
						items = handHelds.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;

                    case AssetTypeEnum.OtherDevices:
                        List<OtherDeviceResponseDTO> otherDevices = await _unitOfWork.EquipmentRepository.GetOtherDeviceAsync();
                        // Mapeamos 
                        items = otherDevices.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
                        break;

                    case AssetTypeEnum.Scanners:
						List<ScannerResponseDTO> scanners = await _unitOfWork.NetworkRepository.GetScannersAsync();
                        items = scanners.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
                        break;
                    case AssetTypeEnum.ServiceAccounts:
                        List<ServiceAccountDTO> servicesAccounts = await _unitOfWork.EquipmentRepository.GetServiceAccountsAsync();
                        items = servicesAccounts.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
                        break;

					default:
                        break;
                }
            }

            // Hardcodeamos los valores por ahora
            dto.Assigned = 10;
            dto.Active = 10;
            dto.Lost = 10;
            dto.Unassigned = 10;
            dto.Inactive = 10;

            // Asignamos la lista dinámica de items
            dto.Items = items;

            response.update(StatusCodes.Status200OK, "Success", dto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving items: {ex.Message}", ex);
            response.update(StatusCodes.Status500, $"Server error: {ex.Message}", new());
        }

        return response;
    }

	public async Task<ResponseT<ItemListResponse>> Delete(AssetTypeEnum? itemType, int id) // Ajuste aquí para usar DeviceTypeEnum
	{
		ResponseT<ItemListResponse> response = new();
		ItemListResponse dto = new();
		itemType ??= AssetTypeEnum.Cellphones;



		// Ejecuta la validación utilizando FluentValidation
		var validationResult = await _validator.ValidateAsync(itemType);
		if (!validationResult.IsValid)
		{
			throw new ValidationException(validationResult.Errors); // Lanza error 400 automáticamente
		}

		try
		{
			List<object> items = new();


			if (itemType.HasValue)
			{
				switch (itemType.Value)
				{
					case AssetTypeEnum.Cellphones:
						await _unitOfWork.EquipmentRepository.CellphoneDeleteAsync("");
						break;

					case AssetTypeEnum.MobileLines:
						List<MobileLineResponseDTO> mobileLine = await _unitOfWork.EquipmentRepository.GetMobileLinesAsync();
						// Mapeamos 
						items = mobileLine.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.Accessories:
						List<AccessoryResponseDTO> accessories = await _unitOfWork.EquipmentRepository.GetAccesoryAsync();
						// Mapeamos 
						items = accessories.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;

					//case AssetTypeEnum.Computers:
					//	List<MobileLineResponseDTO> computers = await _unitOfWork.EquipmentRepository.GetMobileLinesAsync();
					//	// Mapeamos 
					//	items = computers.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
					//	break;

					case AssetTypeEnum.Handhelds:
						List<HandHeldsResponseDTO> handHelds = await _unitOfWork.EquipmentRepository.GetHandHeldsAsync();

						// Mapeamos 
						items = handHelds.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.OtherDevices:
						List<OtherDeviceResponseDTO> otherDevices = await _unitOfWork.EquipmentRepository.GetOtherDeviceAsync();
						// Mapeamos 
						items = otherDevices.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.Scanners:
						List<ScannerResponseDTO> scanners = await _unitOfWork.NetworkRepository.GetScannersAsync();
						items = scanners.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;
					case AssetTypeEnum.ServiceAccounts:
						List<ServiceAccountDTO> servicesAccounts = await _unitOfWork.EquipmentRepository.GetServiceAccountsAsync();
						items = servicesAccounts.ToList<object>(); // Convertimos a List<object> para mantenerlo dinámico
						break;

					// Aquí puedes manejar otros casos en el futuro si agregas más tipos de dispositivos
					// case DeviceTypeEnum.Desktop:
					//     List<DesktopDTO> desktops = await _unitOfWork.DesktopRepository.GetAllItemsAsync();
					//     items.AddRange(desktops);
					//     break;

					default:
						break;
				}
			}

			//// Hardcodeamos los valores por ahora
			//dto.Assigned = 10;
			//dto.Active = 10;
			//dto.Lost = 10;
			//dto.Unassigned = 10;
			//dto.Inactive = 10;

			//// Asignamos la lista dinámica de items
			//dto.Items = items;

			response.update(StatusCodes.Status200OK, "Success", new());
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error retrieving items: {ex.Message}", ex);
			response.update(StatusCodes.Status500, $"Server error: {ex.Message}", new());
		}

		return response;
	}

}
