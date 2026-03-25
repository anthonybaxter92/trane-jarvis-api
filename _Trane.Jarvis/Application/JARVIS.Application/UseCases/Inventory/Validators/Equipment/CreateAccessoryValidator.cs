using FluentValidation;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators.Equipment
{
    public class CreateAccessoryValidator : AbstractValidator<CreateAccessoryRequest>
    {
        public CreateAccessoryValidator()
        {
            RuleFor(x => x.ArticleId)
                .GreaterThan(0).WithMessage("El articulo es obligatorio.");

            RuleFor(x => x.ProviderName)
                .NotEmpty().WithMessage("El proveedor es obligatorio.");

            RuleFor(x => x.InvoiceNumber)
                .NotEmpty().WithMessage("La factura es obligatoria.");

            RuleFor(x => x.ModelName)
                .NotEmpty().WithMessage("El modelo es obligatorio.");

        }
    }
}
