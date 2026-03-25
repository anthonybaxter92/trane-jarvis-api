using FluentValidation;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests.Employee;

namespace JARVIS.Application.UseCases.Validators;

    public class EmployeeUpdateRequestValidator : AbstractValidator<EmployeeUpdateRequest>
    {
        public EmployeeUpdateRequestValidator()
        {
		RuleFor(x => x.EmployeeId)
			.GreaterThan(0).WithMessage("El Id de empleado es obligatorio.");

		RuleFor(x => x.EmployeeName)
			.NotEmpty().WithMessage("El nombre del empleado es obligatorio.");

		RuleFor(x => x.Surname)
			.NotEmpty().WithMessage("El apellido del empleado es obligatorio.");

		RuleFor(x => x.Username)
			.NotEmpty().WithMessage("El username es obligatorio.");

		RuleFor(x => x.Position)
			.NotEmpty().WithMessage("La posición del empleado es obligatorio.");

		RuleFor(x => x.RoleId)
		   .Must(role => Enum.IsDefined(typeof(Roles), role))
		   .WithMessage("El rol seleccionado no es válido.");

	}
}
