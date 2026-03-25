using JARVIS.Application.Ports;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Application.UseCases.Inventory.Strategies;
using JARVIS.Application.UseCases.Inventory;
using JARVIS.Application.UseCases.Order.Strategies;
using JARVIS.Application.UseCases;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.MSSQL;
using JARVIS.Shared.Config;
using Microsoft.Extensions.DependencyInjection;

namespace JARVIS.Tests
{
    public class UnitTestsBase
    {
        protected readonly ServiceProvider _serviceProvider;

        public UnitTestsBase()
        {
            Environment.SetEnvironmentVariable("DatabaseConnectionString", "Data Source=SQL5074.site4now.net;Initial Catalog=db_a61c70_jarvisdb;User Id=db_a61c70_jarvisdb_admin;Password=SDW4brzUNBmW@4p");
          
            var services = new ServiceCollection();


            ConfigParams configParams = new ConfigParams();

            configParams.DB_ConnectionString = Environment.GetEnvironmentVariable("DatabaseConnectionString");


            services.AddScoped<DataContext>();
            services.AddScoped<IUnitOfWork, Infrastructure.UnitOfWork>();

            //Equipment

            services.AddScoped<SavingCellphoneAssetStrategy>();
            services.AddScoped<SavingMobileLineAssetStrategy>();
            services.AddScoped<SavingAccessoryAssetStrategy>();
            services.AddScoped<SavingComputerAssetStrategy>();
            services.AddScoped<SavingHandHeldsAssetStrategy>();
            services.AddScoped<SavingServiceAccountAssetStrategy>();
            services.AddScoped<SavingOtherDeviceAssetStrategy>();

            //Network
            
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



            _serviceProvider = services.BuildServiceProvider();


        }
    }
}