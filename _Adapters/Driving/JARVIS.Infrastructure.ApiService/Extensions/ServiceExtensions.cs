using JARVIS.Application.Ports.Employee;
using JARVIS.Application.Ports;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Application.UseCases.Inventory.Strategies;
using JARVIS.Application.UseCases.Inventory;
using JARVIS.Application.UseCases.Items;
using JARVIS.Application.UseCases;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.MSSQL;
using JARVIS.Management.Application.Ports;
using JARVIS.Application.UseCases.Order;
using JARVIS.Application.UseCases.Order.Strategies;
using JARVIS.Infrastructure.Mailing.Services;
using JARVIS.Application.UseCases.Notification;
using JARVIS.Application.UseCases.Notification.Strategies;

namespace JARVIS.Infrastructure.ApiService.Extensions;

/// <summary>
/// ServiceExtensions
/// </summary>
public static class ServiceExtensions
{
	/// <summary>
	/// RegisterServices
	/// </summary>
	/// <param name="services"></param>
	public static void RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<DataContext>();
        services.AddScoped<IUnitOfWork, Infrastructure.UnitOfWork>();

        //Use cases
        services.AddScoped<IDeviceGetByType, DeviceGetByTypeUseCase>();
        services.AddScoped<IEmployeeAuth, EmployeeAuthUseCase>();
        services.AddScoped<IEmployeeGetByEmail, EmployeeGetByEmailUseCase>();
        services.AddScoped<IEmployeeCreate, EmployeeCreateUseCase>();
        services.AddScoped<IEmployeeUpdate, EmployeeUpdateUseCase>();
        services.AddScoped<IGetDashboard, GetDashboardUseCase>();
        services.AddScoped<IOrderAccessory, OrderAccessoryUseCase>();
        services.AddScoped<IOrderQuery, OrderQueryUseCase>();
        services.AddScoped<IInventoryGetByType, InventoryGetByTypeUseCase>();
        services.AddScoped<INetworkGetByType, NetworkGetByTypeUseCase>();
        services.AddScoped<IGetEmployees, GetEmployeesUseCase>();
        services.AddScoped<IGetEmployees, GetEmployeesUseCase>();
        services.AddScoped<IEmployeeDelete, EmployeeDeleteUseCase>();
        services.AddScoped<IEmployeeGetById, EmployeeGetByIdUseCase>();
        services.AddScoped<ICatalog, CatalogUseCase>();
        services.AddScoped<IGetEmployees, GetEmployeesUseCase>();
        services.AddScoped<IEmployeeDelete, EmployeeDeleteUseCase>();
        services.AddScoped<IEmployeeGetById, EmployeeGetByIdUseCase>();
        services.AddScoped<ICatalog, CatalogUseCase>();


        #region Equipment
        services.AddScoped<SavingComputerAssetStrategy>();

        services.AddScoped<SavingCellphoneAssetStrategy>();
		services.AddScoped<SavingMobileLineAssetStrategy>();
		services.AddScoped<SavingAccessoryAssetStrategy>();

		services.AddScoped<SavingHandHeldsAssetStrategy>();
		services.AddScoped<SavingServiceAccountAssetStrategy>();
		services.AddScoped<SavingOtherDeviceAssetStrategy>();
		#endregion

		#region Network
		services.AddScoped<SavingPadLockAssetStrategy>();
		services.AddScoped<SavingPrinterAssetStrategy>();
		services.AddScoped<SavingScannerAssetStrategy>();
        services.AddScoped<SavingMobileLineAssetStrategy>();
        services.AddScoped<SavingKronosAssetStrategy>();
		services.AddScoped<SavingCctvAssetStrategy>();
		services.AddScoped<SavingAccessPointAssetStrategy>();
		services.AddScoped<SavingHandHeldsAssetStrategy>();
		services.AddScoped<SavingOTDeviceAssetStrategy>();

        services.AddScoped<SavingVlanAssetStrategy>();
        services.AddScoped<SavingUpsAssetStrategy>();
        #endregion Network

        services.AddScoped<CreatingOrderComputerStrategy>();
        services.AddScoped<UpdatingOrderComputerStrategy>();
        services.AddScoped<DeletingOrderComputerStrategy>();
        services.AddScoped<ReceivingOrderComputerStrategy>();
        services.AddScoped<CreatingOrderAccessoryStrategy>();
        services.AddScoped<UpdatingOrderAccessoryStrategy>();
        services.AddScoped<DeletingOrderAccessoryStrategy>();
        services.AddScoped<ReceivingOrderAccessoryStrategy>();


        services.AddScoped<ISaveAssetBehaviour, SavingCellphoneAssetStrategy>();

        services.AddScoped<IAssetStrategyFactory, AssetStrategyFactory>();

        services.AddScoped<ISaveAsset, SaveAssetUseCase>();

        //services.AddScoped<IUpdateAsset, UpdateAssetUseCase>();
        services.AddScoped<IOrderStrategyFactory, OrderStrategyFactory>();

        services.AddScoped<IOrderCommand, OrderCommandUseCase>();


        services.AddScoped<IMailingService, MailingService>();

        services.AddScoped<INotification, NotificationUseCase>();
        services.AddScoped<ComputerMissingPOFormattingStrategy>();

        
        services.AddScoped<INotificationFormatStrategyFactory, NotificationFormatStrategyFactory>();


    }
}