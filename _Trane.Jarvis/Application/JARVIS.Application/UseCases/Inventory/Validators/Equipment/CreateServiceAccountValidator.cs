using FluentValidation;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators
{
    public class CreateServiceAccountValidator : AbstractValidator<CreateServiceAccountRequest>
    {
        public CreateServiceAccountValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

            RuleFor(x => x.Owner)
                .NotEmpty().WithMessage("Owner is required.")
                .MaximumLength(100).WithMessage("Owner cannot exceed 100 characters.");

            RuleFor(x => x.LastPassword)
                .NotEmpty().WithMessage("LastPassword is required.")
                .MaximumLength(100).WithMessage("LastPassword cannot exceed 100 characters.");

            RuleFor(x => x.PlantId)
                .GreaterThan(0).WithMessage("PlantId must be greater than 0.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
        }
    }

}
