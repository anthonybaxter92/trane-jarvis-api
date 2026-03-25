using FluentValidation;
using JARVIS.Shared.Requests.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators.Network
{
    public class CreateCctvValidator : AbstractValidator<CreateCctvRequest>
    {
        public CreateCctvValidator()
        {
            RuleFor(x => x.CctvName)
                .NotEmpty().WithMessage("El nombre de la cámara es obligatorio.");
        }
    }
}
