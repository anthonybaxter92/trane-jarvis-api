using FluentValidation;
using JARVIS.Application.Ports;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Items;
using System.Text.Json;

namespace JARVIS.Application.UseCases.Items;
/// <summary>
/// RetrieveNetworkUseCase
/// </summary>
public class NetworkGetByTypeUseCase : INetworkGetByType
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoggerService _logger;
    private readonly IValidator<AssetTypeEnum?> _validator; // Ajuste aquí para usar DeviceTypeEnum

    public NetworkGetByTypeUseCase(
        ILoggerService logger,
        IUnitOfWork unitOfWork,
        IValidator<AssetTypeEnum?> validator) // Ajuste aquí también
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _validator = validator;
    }

    public async Task<ResponseT<ItemListResponse>> Execute(AssetTypeEnum? itemType) // Ajuste aquí para usar NetWorkTypeEnum
    {
        ResponseT<ItemListResponse> response = new();
        ItemListResponse dto = new();
        itemType ??= AssetTypeEnum.PadLock;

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
					case AssetTypeEnum.PadLock:
						List<PadLockResponseDTO> padlockDTO =
						await _unitOfWork.NetworkRepository.GetPadLockAsync();

						// Mapeamos 
						items = padlockDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.Printers:
						List<PrinterResponseDTO> PrinterDTO =
						await _unitOfWork.NetworkRepository.GetPrinterAsync();

						// Mapeamos 
						items = PrinterDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;
                    case AssetTypeEnum.Switches:
						//List<object> switches = SimulateSwitchData();
						//items = switches;
                        List<SwitchResponseDTO> switchDTO = await _unitOfWork.NetworkRepository.GetSwitchAsync();

						// Obtener todas las listas de PortsDetails
						//List<SwitchPortsDTO> allPortsDetails = switchDTO
						//	.Where(s => s.PortsDetails != null) // Filtrar nulos
						//	.SelectMany(s => s.PortsDetails)
						//	.ToList();

						// Mapeamos de switchDTO objeto
						items = switchDTO.ToList<object>();
						break;

					case AssetTypeEnum.UPS:
						List<UpsResponseDTO> upsDTO = new() { };
						upsDTO = await _unitOfWork.NetworkRepository.GetUpsAsync();

						// Mapeamos 
						items = upsDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.VLANS:
						List<VlanResponseDTO> vlanDTO =
						await _unitOfWork.NetworkRepository.GetVlanAsync();

						// Mapeamos 
						items = vlanDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.AccessPoints:
						List<AccessPointResponseDTO> apDTO =
						await _unitOfWork.NetworkRepository.GetAccessPointAsync();

						// Mapeamos 
						items = apDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.Kronos:
						List<KronosResponseDTO> kronosDTO =
						await _unitOfWork.NetworkRepository.GetKronosAsync();

						// Mapeamos 
						items = kronosDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.IDF:
						List<IdfResponseDTO> idfsDTO =
						await _unitOfWork.NetworkRepository.GetIdfAsync();

						// Mapeamos 
						items = idfsDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.OTDevices:
						List<OTDeviceResponseDTO> otdeviceDTO =
						await _unitOfWork.NetworkRepository.GetOTDeviceAsync();
						// Mapeamos 
						items = otdeviceDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;

					case AssetTypeEnum.CCTV:
						List<CCTvResponseDTO> cctvDTO =
						await _unitOfWork.NetworkRepository.GetCCTvAsync();

						// Mapeamos 
						items = cctvDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
						break;
                    //case AssetTypeEnum.PatchPanel:
                    //    items = SimulatePatchPanelData();

                    //    break;
                    case AssetTypeEnum.PatchPanel:
                        List<PatchPanelResponseDTO> ppDTO = await _unitOfWork.NetworkRepository.GetPatchPanelAsync();

                        // Mapeamos 
                        items = ppDTO.ToList<object>();// Convertimos a List<object> para mantenerlo dinámico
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

    private List<object> SimulatePatchPanelData()
    {
        var patchPanels = new List<PatchPanelResponseDTO>();

        for (int i = 1; i <= 3; i++)
        {
            int totalNodes = 48;
            int damagedNodes = i;
            int usedNodes = 20 + i;
            int availableNodes = totalNodes - (damagedNodes + usedNodes);

            var patchPanelDto = new PatchPanelResponseDTO
            {
                PatchPanelName = $"PatchPanel-{i}",
                PlantName = $"Plant-{i}",
                IdfName = $"IDF-{i}",
                //NodeName = $"NodeGroup-{i}",
                NodesDetails = new List<PatchPanelNodesDTO>
                {
                    new PatchPanelNodesDTO
                    {
                        UsedNodes = Enumerable.Range(1, usedNodes).Select(n => new NodeDTO { NodeName = $"Node-{n}" }).ToList(),
                        AvailableNodes = Enumerable.Range(usedNodes + 1, availableNodes).Select(n => new NodeDTO { NodeName = $"Node-{n}" }).ToList(),
                        DamagedNodes = Enumerable.Range(totalNodes - damagedNodes + 1, damagedNodes).Select(n => new NodeDTO { NodeName = $"Node-{n}" }).ToList()
                    }
                }
            };

            patchPanels.Add(patchPanelDto);
        }

        return patchPanels.Cast<object>().ToList();
    }
    private List<object> SimulateSwitchData()
    {
        var switches = new List<SwitchResponseDTO>();

        for (int i = 1; i <= 3; i++)
        {
            int totalPorts = 24;
            int damagedPorts = i;
            int usedPorts = 10 + i;
            int availablePorts = totalPorts - (damagedPorts + usedPorts);

            var switchDto = new SwitchResponseDTO
            {
                SwitchName = $"Switch-{i}",
                PlantName = $"Plant-{i}",
                PcTypeName = "Managed",
                SwitchSerialNumber = $"SN-{1000 + i}",
                IpAddress = $"192.168.1.{i}",
                MacAddress = $"00:1B:44:11:3A:{i:D2}",
                Core = "Core-1",
                VlanName = $"VLAN-{100 + i}",
                IdfName = $"IDF-{i}",
                AliasName = $"Alias-{i}",
                Ap = i % 2 == 0 ? $"AP-{i}" : null,
                PortsNumber = totalPorts,
                DamagedPorts = damagedPorts,
                Comments = i % 2 == 0 ? "Maintenance required" : null,
                PortsDetails = new List<SwitchPortsDTO>
                {
                    new SwitchPortsDTO
                    {
                        UsedPorts = Enumerable.Range(1, usedPorts).Select(p => new PortDTO { PortName = $"Port-{p}" }).ToList(),
                        AvailablePorts = Enumerable.Range(usedPorts + 1, availablePorts).Select(p => new AvailablePortsDTO { PortName = $"Port-{p}", 
                        //AreaName ="Area1", VlanName= "130" 
                        }).ToList(),
                        DamagedPorts = Enumerable.Range(totalPorts - damagedPorts + 1, damagedPorts).Select(p => new PortDTO { PortName = $"Port-{p}" }).ToList()
                    }
                }
            };

            switches.Add(switchDto);
        }

        return switches.Cast<object>().ToList();
    }

}
