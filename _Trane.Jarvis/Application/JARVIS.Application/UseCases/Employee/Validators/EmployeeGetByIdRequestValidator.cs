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

public class EmployeeGetByIdRequestValidator : AbstractValidator<EmployeeGetByIdRequest>
{
	public EmployeeGetByIdRequestValidator()
	{
		RuleFor(x => x.Id)
			.GreaterThan(0).WithMessage("El Id de empleado es obligatorio.");
	}
}
