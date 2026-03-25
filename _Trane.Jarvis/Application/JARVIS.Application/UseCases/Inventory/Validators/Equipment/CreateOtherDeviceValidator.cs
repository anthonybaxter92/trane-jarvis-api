using FluentValidation;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators.Equipment
{
    public class CreateOtherDeviceValidator : AbstractValidator<CreateOtherDeviceRequest>
    {
        public CreateOtherDeviceValidator()
        {
            RuleFor(x => x.PlantId)
                .GreaterThan(0).WithMessage("La planta es obligatorio.");

            RuleFor(x => x.OtherDeviceName)
                .NotEmpty().WithMessage("El equipo es obligatoria.");

            RuleFor(x => x.SwitchName)
                .NotEmpty().WithMessage("El switch es obligatorio.");

            RuleFor(x => x.PatchPanelName)
                .NotEmpty().WithMessage("El patch panel Number es obligatorio.");

        }
    }
}
