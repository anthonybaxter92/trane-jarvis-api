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
    /// CreatePrinterValidator
    /// </summary>
    public class CreatePrinterValidator : AbstractValidator<CreatePrinterRequest>
    {
        public CreatePrinterValidator()
        {
            RuleFor(x => x.PrinterName)
                .NotEmpty().WithMessage("El Nombre es obligatorio.");

        }
    }
}

