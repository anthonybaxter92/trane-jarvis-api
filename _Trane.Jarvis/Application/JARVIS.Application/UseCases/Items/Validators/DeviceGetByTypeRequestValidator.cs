using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using JARVIS.Shared.Enums;

namespace JARVIS.Application.UseCases.Items.Validators
{

    public class DeviceGetByTypeRequestValidator : AbstractValidator<AssetTypeEnum?>
    {
        public DeviceGetByTypeRequestValidator()
        {
            RuleFor(x => x)
               
                .IsInEnum().WithMessage("Invalid DeviceType."); // Verifica que sea un valor del enum
        }
    }

}
