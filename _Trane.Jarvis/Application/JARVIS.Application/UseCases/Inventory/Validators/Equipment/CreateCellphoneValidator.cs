using FluentValidation;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators
{
  
    public class CreateCellphoneValidator : AbstractValidator<CreateCellphoneRequest>
    {
        public CreateCellphoneValidator()
        {
            RuleFor(x => x.Imei)
                .NotEmpty().WithMessage("El IMEI es obligatorio.");

        }
    }
}
