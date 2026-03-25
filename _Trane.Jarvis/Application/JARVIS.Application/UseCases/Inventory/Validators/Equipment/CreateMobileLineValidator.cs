using FluentValidation;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators.Equipment
{
    /// <summary>
    /// CreateMobileLineValidator
    /// </summary>
    public class CreateMobileLineValidator : AbstractValidator<CreateMobileLineRequest>
    {
        public CreateMobileLineValidator()
        {
            RuleFor(x => x.LineNumber)
                .NotNull().WithMessage("El número de linea es obligatorio.")
                .NotEmpty().WithMessage("El número de linea es obligatorio.");


            RuleFor(x => x.SIM)
                .NotNull().WithMessage("El SIM es obligatorio.")
                .NotEmpty().WithMessage("El SIM es obligatorio.");

            RuleFor(x => x.CarrierName)
                .NotEmpty().WithMessage("El operador de telefonía es obligatorio.");

            RuleFor(x => x.StartDate)
                .NotNull().WithMessage("El Fecha inicial es obligatorio.")
                .Must(fecha => fecha.HasValue).WithMessage("Debes ingresar una fecha válida");

            RuleFor(x => x.EndDate)
                .NotNull().WithMessage("El Fecha final es obligatorio.")
                .Must(fecha => fecha.HasValue).WithMessage("Debes ingresar una fecha final válida");

            RuleFor(x => x.Plans)
                .NotEmpty().WithMessage("El plan es obligatorio.");

            RuleFor(x => x.Comments)
                .NotEmpty().WithMessage("El Serial Number es obligatorio.");

            RuleFor(x => x.StatusName)
                .NotEmpty().WithMessage("El Estatus es obligatorio.");

        }
    }

}
