using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using JARVIS.Shared.Enums;

namespace JARVIS.Application.UseCases.Items.Validators
{

    public class NetworkGetByTypeRequestValidator : AbstractValidator<AssetTypeEnum?>
    {
        public NetworkGetByTypeRequestValidator()
        {
            RuleFor(x => x)
               
                .IsInEnum().WithMessage("Invalid NetworkType."); // Verifica que sea un valor del enum
        }
    }

}
