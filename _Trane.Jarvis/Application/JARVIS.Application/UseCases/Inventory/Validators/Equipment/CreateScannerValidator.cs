using FluentValidation;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators.Equipment
{
    public class CreateScannerValidator : AbstractValidator<CreateScannerRequest>
    {
        public CreateScannerValidator()
        {
            RuleFor(x => x.PlantId)
                .GreaterThan(0).WithMessage("El Id de planta es obligatorio.");

            RuleFor(x => x.AreaId)
                .GreaterThan(0).WithMessage("El Id de planta es obligatorio.");

            RuleFor(x => x.OnVti)
                .NotNull().WithMessage("El campo OnVti no puede ser nulo.")
                .Must(x => x == true || x == false)
                .WithMessage("El campo OnVti solo puede ser verdadero (true) o falso (false).");

            RuleFor(x => x.BrandName)
                .NotEmpty().WithMessage("La Marca es obligatoria.");

            RuleFor(x => x.ModelName)
                .NotEmpty().WithMessage("El modelo es obligatorio.");

            RuleFor(x => x.ScannerSerialNumber)
                .NotEmpty().WithMessage("El Serial Number es obligatorio.");

            RuleFor(x => x.OnVti)
                .NotNull().WithMessage("El campo OnComputer no puede ser nulo.")
                .Must(x => x == true || x == false)
                .WithMessage("El campo OnComputer solo puede ser verdadero (true) o falso (false).");

            RuleFor(x => x.ServiceTag)
                .NotEmpty().WithMessage("El Service Tag Number es obligatorio.");

            RuleFor(x => x.Config)
                .NotNull().WithMessage("El campo Config no puede ser nulo.")
                .Must(x => x == true || x == false)
                .WithMessage("El campo Config solo puede ser verdadero (true) o falso (false).");

        }
    }
}
