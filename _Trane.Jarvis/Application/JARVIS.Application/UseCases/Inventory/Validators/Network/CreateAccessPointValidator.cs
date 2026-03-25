using FluentValidation;
using JARVIS.Shared.Requests.Network;

namespace JARVIS.Application.UseCases.Inventory.Validators.Network;

public class CreateAccessPointValidator : AbstractValidator<CreateAccessPointRequest>
{
	public CreateAccessPointValidator()
	{
		RuleFor(x => x.AccessPointName)
			.NotEmpty().WithMessage("El nombre del punto de acceso es obligatorio.");
	}
}