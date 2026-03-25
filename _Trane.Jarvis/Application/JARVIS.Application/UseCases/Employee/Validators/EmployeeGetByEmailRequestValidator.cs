using FluentValidation;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Validators;

public class EmployeeGetByEmailRequestValidator : AbstractValidator<EmployeeGetByEmailRequest>
{
	public EmployeeGetByEmailRequestValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage("Email es requerido.")
			.EmailAddress().WithMessage("Formato de correo electrónico no válido.");
	}
}
