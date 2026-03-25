using FluentValidation;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators.Network
{

	/// <summary>
	/// CreateKronosValidator
	/// </summary>
	public class CreateKronosValidator : AbstractValidator<CreateKronosRequest>
	{
		public CreateKronosValidator()
		{
			RuleFor(x => x.Title)
				.NotEmpty().WithMessage("El Nombre es obligatorio.");

		}
	}
}
