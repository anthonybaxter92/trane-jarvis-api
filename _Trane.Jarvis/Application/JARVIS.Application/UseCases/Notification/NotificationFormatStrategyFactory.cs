using JARVIS.Application.UseCases.Inventory.Strategies;
using JARVIS.Application.UseCases.Notification.Behaviours;
using JARVIS.Application.UseCases.Notification.Strategies;
using JARVIS.Shared.Enums;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Notification
{
    /// <summary>
    /// INotificationFormatStrategyFactory
    /// </summary>
    public interface INotificationFormatStrategyFactory
    {
        /// <summary>
        /// SaveAssetStrategy
        /// </summary>
        /// <param name="assetType"></param>
        /// <returns></returns>
        INotificationFormattingBehaviour CreateStrategy(MailingFormatTypeEnum type); // Método genérico que todas las estrategias implementarán.


    }

    /// <summary>
    /// NotificationFormatStrategyFactory
    /// </summary>
    public class NotificationFormatStrategyFactory : INotificationFormatStrategyFactory
    {
        private readonly IServiceProvider _serviceProvider;


        public NotificationFormatStrategyFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // Método para obtener la estrategia correspondiente según el tipo de activo.
        public INotificationFormattingBehaviour CreateStrategy(MailingFormatTypeEnum type)
        {
            return type switch
            {
                MailingFormatTypeEnum.ComputerMissingPO => _serviceProvider.GetRequiredService<ComputerMissingPOFormattingStrategy>(),
                //MailingFormatTypeEnum.ComputerMissingAnnex => _serviceProvider.GetRequiredService<ComputerMissingAnnexFormattingStrategy>(),
                //MailingFormatTypeEnum.ComputerContractExpiring => _serviceProvider.GetRequiredService<ComputerContractExpiringFormattingStrategy>(),
                //MailingFormatTypeEnum.AccessoryMissingInvoice => _serviceProvider.GetRequiredService<AccessoryMissingInvoiceFormattingStrategy>(),
                //MailingFormatTypeEnum.AccessoryMissingCPO => _serviceProvider.GetRequiredService<AccessoryMissingCPOFormattingStrategy>(),
                //MailingFormatTypeEnum.UserDeactivationAlert => _serviceProvider.GetRequiredService<UserDeactivationAlertFormattingStrategy>(),

                _ => throw new ArgumentException("Tipo de activo no soportado", nameof(type)),
            };
        }


    }
}
