using FluentValidation;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators.Equipment
{
    public class CreateOTDeviceValidator : AbstractValidator<CreateOTDeviceRequest>
    {
        public CreateOTDeviceValidator()
        {
            RuleFor(x => x.PlantId)
                .GreaterThan(0).WithMessage("La planta es obligatorio.");

            RuleFor(x => x.OTDeviceName)
                .NotEmpty().WithMessage("El equipo es obligatoria.");

            RuleFor(x => x.SwitchName)
                .NotEmpty().WithMessage("El switch es obligatorio.");

            RuleFor(x => x.PatchPanelName)
                .NotEmpty().WithMessage("El patch panel number es obligatorio.");

        }
    }
}
