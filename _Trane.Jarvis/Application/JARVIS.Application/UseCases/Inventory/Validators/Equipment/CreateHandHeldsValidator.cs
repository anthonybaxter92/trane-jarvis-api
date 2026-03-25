using FluentValidation;
using JARVIS.Shared.Requests.Equipment;

namespace JARVIS.Application.UseCases.Inventory.Validators.Equipment;

public class CreateHandHeldsValidator : AbstractValidator<CreateHandHeldsRequest>
{
	public CreateHandHeldsValidator()
	{
		RuleFor(x => x.DeviceName)
			.NotEmpty().WithMessage("El nombre del dispositivo es obligatorio.")
			.MaximumLength(100).WithMessage("El nombre del dispositivo no puede superar los 100 caracteres.");

		RuleFor(x => x.StatusName)
			.NotEmpty().WithMessage("El estatus es obligatorio.")
			.MaximumLength(50).WithMessage("El estatus no puede superar los 50 caracteres.");

		RuleFor(x => x.ModelName)
			.NotEmpty().WithMessage("El modelo es obligatorio.")
			.MaximumLength(50).WithMessage("El modelo no puede superar los 50 caracteres.");

		RuleFor(x => x.HandHeldSerialNumber)
			.NotEmpty().WithMessage("El númbre de serie del dispositivo es obligatorio.")
			.MaximumLength(100).WithMessage("El númbre de serie del dispositivo no puede superar los 100 caracteres.");
	}
}
