using FluentValidation;
using JARVIS.Shared.Requests.Employee;


namespace JARVIS.Application.UseCases.Validators;

public class EmployeeDeleteRequestValidator : AbstractValidator<EmployeeDeleteRequest>
{
    public EmployeeDeleteRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El Id de empleado es obligatorio.");

		}
}
