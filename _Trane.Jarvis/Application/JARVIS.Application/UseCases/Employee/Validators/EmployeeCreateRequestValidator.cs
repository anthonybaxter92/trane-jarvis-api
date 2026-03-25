using FluentValidation;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests.Employee;

namespace JARVIS.Application.UseCases.Validators;

public class EmployeeCreateRequestValidator : AbstractValidator<EmployeeCreateRequest>
{
    public EmployeeCreateRequestValidator()
    {
	RuleFor(x => x.EmployeeName)
		.NotEmpty().WithMessage("El nombre del empleado es obligatorio.");

	RuleFor(x => x.Surname)
		.NotEmpty().WithMessage("El apellido del empleado es obligatorio.");

	RuleFor(x => x.Email)
		.NotEmpty().WithMessage("Email es obligatorio.")
		.EmailAddress().WithMessage("Formato de correo electrónico no válido.");

	RuleFor(x => x.Position)
		.NotEmpty().WithMessage("El posición del empleado es obligatorio.");

	RuleFor(x => x.RoleId)
		.Must(role => Enum.IsDefined(typeof(Roles), role))
		.WithMessage("El rol seleccionado no es válido.");
}
}
