using FluentValidation;
using JARVIS.Shared.Requests.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators
{

    /// <summary>
    /// CreateUpsValidator
    /// </summary>
    public class CreateUpsValidator : AbstractValidator<CreateUpsRequest>
    {
        public CreateUpsValidator()
        {
            RuleFor(x => x.UpsTitle)
                .NotEmpty().WithMessage("El Nombre es obligatorio.");

        }
    }
}
