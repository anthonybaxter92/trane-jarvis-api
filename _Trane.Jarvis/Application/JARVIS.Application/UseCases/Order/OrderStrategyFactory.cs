using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Application.UseCases.Inventory.Strategies;
using JARVIS.Application.UseCases.Order.Behaviours;
using JARVIS.Application.UseCases.Order.Strategies;
using JARVIS.Shared.Enums;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases
{
    /// <summary>
    /// IAssetStrategy
    /// </summary>
    public interface IOrderStrategyFactory
    {
        /// <summary>
        /// GetStrategy
        /// </summary>
        /// <param name="assetType"></param>
        /// <returns></returns>
        IOrderCommandBehaviour CreateStrategy(OrderTypeEnum orderType, CommandTypeEnum commandType); // Método genérico que todas las estrategias implementarán.
    }

    /// <summary>
    /// OrderStrategyFactory
    /// </summary>
    public class OrderStrategyFactory : IOrderStrategyFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public OrderStrategyFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // Obtener la estrategia basada en OrderType y CommandType.
        public IOrderCommandBehaviour CreateStrategy(OrderTypeEnum orderType, CommandTypeEnum commandType)
        {
            // Validación de CommandType, para asegurarte de que esté correctamente manejado por las estrategias
            if (!Enum.IsDefined(typeof(CommandTypeEnum), commandType))
            {
                throw new ArgumentException($"Comando {commandType} no soportado.", nameof(commandType));
            }

            // La estrategia es determinada por OrderType y CommandType
            return orderType switch
            {
                OrderTypeEnum.Computer => CreateComputerStrategy(commandType),
                OrderTypeEnum.Accessory => CreateAccessoryStrategy(commandType),
                _ => throw new ArgumentException($"Tipo de orden {orderType} no soportado.", nameof(orderType)),
            };
        }

        private IOrderCommandBehaviour CreateComputerStrategy(CommandTypeEnum commandType)
        {
            return commandType switch
            {
                CommandTypeEnum.Create => _serviceProvider.GetRequiredService<CreatingOrderComputerStrategy>(),
                CommandTypeEnum.Update => _serviceProvider.GetRequiredService<UpdatingOrderComputerStrategy>(),
                CommandTypeEnum.Delete => _serviceProvider.GetRequiredService<DeletingOrderComputerStrategy>(),
                CommandTypeEnum.Receive => _serviceProvider.GetRequiredService<ReceivingOrderComputerStrategy>(),
                _ => throw new ArgumentException("Comando de computadora no soportado", nameof(commandType)),
            };
        }

        private IOrderCommandBehaviour CreateAccessoryStrategy(CommandTypeEnum commandType)
        {
            return commandType switch
            {
                CommandTypeEnum.Create => _serviceProvider.GetRequiredService<CreatingOrderAccessoryStrategy>(),
                CommandTypeEnum.Update => _serviceProvider.GetRequiredService<UpdatingOrderAccessoryStrategy>(),
                CommandTypeEnum.Delete => _serviceProvider.GetRequiredService<DeletingOrderAccessoryStrategy>(),
                CommandTypeEnum.Receive => _serviceProvider.GetRequiredService<ReceivingOrderAccessoryStrategy>(),
                _ => throw new ArgumentException("Comando de accesorio no soportado", nameof(commandType)),
            };
        }
    }


}
