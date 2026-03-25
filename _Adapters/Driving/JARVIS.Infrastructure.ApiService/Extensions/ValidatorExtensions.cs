using FluentValidation;
using FluentValidation.AspNetCore;
using JARVIS.Application.UseCases.Inventory.Validators;
using JARVIS.Application.UseCases.Inventory.Validators.Equipment;
using JARVIS.Application.UseCases.Inventory.Validators.Network;
using JARVIS.Application.UseCases.Items.Validators;
using JARVIS.Application.UseCases.Order.Validators;
using JARVIS.Application.UseCases.Validators;
using JARVIS.Domain.Entities;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;

namespace JARVIS.Infrastructure.ApiService.Extensions;

/// <summary>
/// ValidatorExtensions
/// </summary>
public static class ValidatorExtensions
{
	/// <summary>
	/// AddValidators
	/// </summary>
	/// <param name="services"></param>
	public static void AddValidators(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<EmployeeCreateRequestValidator>();
		#region Device
		services.AddValidatorsFromAssemblyContaining<CreateCellphoneValidator>();
		services.AddValidatorsFromAssemblyContaining<CreateMobileLineValidator>();
		services.AddValidatorsFromAssemblyContaining<CreateAccessoryValidator>();
		services.AddValidatorsFromAssemblyContaining<CreatePrinterValidator>();
		services.AddValidatorsFromAssemblyContaining<CreateScannerValidator>();
		services.AddValidatorsFromAssemblyContaining<CreateOtherDeviceValidator>();
		#endregion Temina Device
		services.AddValidatorsFromAssemblyContaining<CreateServiceAccountValidator>();

		#region Network
		services.AddValidatorsFromAssemblyContaining<CreatePadLockValidator>();
		services.AddValidatorsFromAssemblyContaining<CreatePrinterValidator>();
		//Switch N/A
		services.AddValidatorsFromAssemblyContaining<CreateUpsValidator>();
		services.AddValidatorsFromAssemblyContaining<CreateVlanValidator>();
		services.AddValidatorsFromAssemblyContaining<CreateAccessPointValidator>();
		services.AddValidatorsFromAssemblyContaining<CreateKronosValidator>();
		//IDFs N/A
		//OTDevices
		services.AddValidatorsFromAssemblyContaining<CreateCctvValidator>();
		#endregion termina Network

		services.AddValidatorsFromAssemblyContaining<DeviceGetByTypeRequestValidator>();
		
        

        services.AddValidatorsFromAssemblyContaining<CreateComputerValidator>();





        services.AddValidatorsFromAssemblyContaining<SaveOrderAccessoryValidator>();
        services.AddValidatorsFromAssemblyContaining<SaveOrderComputerValidator>();



        
        services.AddValidatorsFromAssemblyContaining<EmployeeDeleteRequestValidator>();
        services.AddValidatorsFromAssemblyContaining<EmployeeGetByEmailRequestValidator>();
        services.AddValidatorsFromAssemblyContaining<EmployeeAuthRequestValidator>();
        services.AddValidatorsFromAssemblyContaining<EmployeeGetByIdRequestValidator>();
        services.AddValidatorsFromAssemblyContaining<EmployeeUpdateRequestValidator>();

    }
}
