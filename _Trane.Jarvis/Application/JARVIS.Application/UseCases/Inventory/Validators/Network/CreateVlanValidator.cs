using FluentValidation;
using JARVIS.Shared.Requests.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators
{
    

    public class CreateVlanValidator : AbstractValidator<CreateVlanRequest>
    {
        public CreateVlanValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("El Title es obligatorio.");

        }
    }
}
