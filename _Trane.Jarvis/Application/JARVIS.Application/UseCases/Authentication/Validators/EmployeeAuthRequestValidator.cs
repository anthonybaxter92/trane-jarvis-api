using FluentValidation;
using JARVIS.Shared.Requests;

namespace JARVIS.Application.UseCases.Validators
{
	public class EmployeeAuthRequestValidator : AbstractValidator<EmployeeAuthRequest>
	{
		public EmployeeAuthRequestValidator()
		{
			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email es requerido.")
				.EmailAddress().WithMessage("Formato de correo electrónico no válido.");
		}
	}

}
