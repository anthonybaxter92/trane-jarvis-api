using FluentValidation;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Validators
{

    /// <summary>
    /// CreatePadLockValidator
    /// </summary>
    public class CreatePadLockValidator : AbstractValidator<CreatePadLockRequest>
    {
        public CreatePadLockValidator()
        {
            RuleFor(x => x.PadLockName)
                 .NotEmpty().WithMessage("El nombre del candado es obligatorio.");
        }
    }

}
