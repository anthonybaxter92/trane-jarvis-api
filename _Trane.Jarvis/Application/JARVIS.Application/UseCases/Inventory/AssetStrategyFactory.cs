using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Application.UseCases.Inventory.Strategies;
using JARVIS.Domain.Ports;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory
{

    /// <summary>
    /// IAssetStrategyFactory
    /// </summary>
    public interface IAssetStrategyFactory
    {
        /// <summary>
        /// SaveAssetStrategy
        /// </summary>
        /// <param name="assetType"></param>
        /// <returns></returns>
        ISaveAssetBehaviour SaveAssetStrategy(AssetTypeEnum assetType); // Método genérico que todas las estrategias implementarán.

        
    }

    /// <summary>
    /// AssetStrategyFactory
    /// </summary>
    public class AssetStrategyFactory : IAssetStrategyFactory
    {   
        private readonly IServiceProvider _serviceProvider;


        public AssetStrategyFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // Método para obtener la estrategia correspondiente según el tipo de activo.
        public ISaveAssetBehaviour SaveAssetStrategy(AssetTypeEnum assetType)
        {
            return assetType switch
            {
                AssetTypeEnum.Cellphones => _serviceProvider.GetRequiredService<SavingCellphoneAssetStrategy>(),
                AssetTypeEnum.MobileLines => _serviceProvider.GetRequiredService<SavingMobileLineAssetStrategy>(),
                AssetTypeEnum.Accessories => _serviceProvider.GetRequiredService<SavingAccessoryAssetStrategy>(),
                AssetTypeEnum.Computers => _serviceProvider.GetRequiredService<SavingComputerAssetStrategy>(),
                AssetTypeEnum.Handhelds => _serviceProvider.GetRequiredService<SavingHandHeldsAssetStrategy>(),
                AssetTypeEnum.ServiceAccounts => _serviceProvider.GetRequiredService<SavingServiceAccountAssetStrategy>(),
				AssetTypeEnum.OtherDevices => _serviceProvider.GetRequiredService<SavingOtherDeviceAssetStrategy>(),
				AssetTypeEnum.PadLock => _serviceProvider.GetRequiredService<SavingPadLockAssetStrategy>(),
                AssetTypeEnum.Printers => _serviceProvider.GetRequiredService<SavingPrinterAssetStrategy>(),
                AssetTypeEnum.Scanners => _serviceProvider.GetRequiredService<SavingScannerAssetStrategy>(),
                AssetTypeEnum.UPS => _serviceProvider.GetRequiredService<SavingUpsAssetStrategy>(),
                AssetTypeEnum.VLANS => _serviceProvider.GetRequiredService<SavingVlanAssetStrategy>(),
                AssetTypeEnum.AccessPoints => _serviceProvider.GetRequiredService<SavingAccessPointAssetStrategy>(),
                AssetTypeEnum.Kronos => _serviceProvider.GetRequiredService<SavingKronosAssetStrategy>(),
                AssetTypeEnum.OTDevices => _serviceProvider.GetRequiredService<SavingOTDeviceAssetStrategy>(),
                AssetTypeEnum.CCTV => _serviceProvider.GetRequiredService<SavingCctvAssetStrategy>(),
                _ => throw new ArgumentException("Tipo de activo no soportado", nameof(assetType)),
            };
        }

      
    }
}
