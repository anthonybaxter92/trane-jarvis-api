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
    public class CreateComputerValidator : AbstractValidator<ComputerDTO>
    {
        public CreateComputerValidator()
        {
           

        }
    }
}
