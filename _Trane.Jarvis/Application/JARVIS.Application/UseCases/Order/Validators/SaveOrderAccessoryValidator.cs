using FluentValidation;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;

namespace JARVIS.Application.UseCases.Inventory.Validators
{

    /// <summary>
    /// CreatePadLockValidator
    /// </summary>
    public class SaveOrderAccessoryValidator : AbstractValidator<SaveOrderAccessoryRequest>
    {
        public SaveOrderAccessoryValidator()
        {
			//RuleFor(x => x.Applicant)
			//	 .NotEmpty().WithMessage("El Solicitante es obligatorio.");

			//RuleFor(x => x.ApplicantUser)
			//	.NotEmpty().WithMessage("El usuario que solicita es obligatorio.");

			//RuleFor(x => x.Ritm)
			//	.NotEmpty().WithMessage("El Ritm es obligatorio.");

			//RuleFor(x => x.RequestCoupa)
			//	.NotEmpty().WithMessage("El RequestCoupa es obligatorio.");

			//RuleFor(x => x.ProviderName)
			//	.NotEmpty().WithMessage("El Proveedor es obligatorio.");

			//RuleFor(x => x.ArticleId)
			//	.GreaterThan(0).WithMessage("El Articulo es obligatorio.");

			//RuleFor(x => x.Quantity)
			//	.GreaterThan(0).WithMessage("El Cantidad debe ser mayor a cero.")
			//	.InclusiveBetween(1, 1000).WithMessage("La cantidad debe estar entre 1 y 1000.");

			//RuleFor(x => x.UnitCost)
			//	.GreaterThan(0).WithMessage("El costo unidad debe ser mayor a cero.");

			//RuleFor(x => x.TotalCost)
			//	.GreaterThan(0).WithMessage("El total unidad debe ser mayor a cero.");

			//RuleFor(x => x.Cpo)
			//	.NotEmpty().WithMessage("El Cpo es obligatorio.");

			//RuleFor(order => order.TotalCost)
			//	.Equal(order => order.Quantity * order.UnitCost)
			//	.WithMessage(order => $"El costo total ({order.TotalCost}) debe ser igual a la cantidad ({order.Quantity}) multiplicada por el costo unitario ({order.UnitCost}).");

			//RuleFor(x => x.OrderType)
			//.Must(role => role == "Accessory" || role == "Computer")
			//.NotEmpty().WithMessage("El tipo de ordern de compra solo puede ser Accessory o Computer.");

			//RuleFor(x => x.OrderStatus)
			//.Must(status => status == "Pendiente" || status == "Pendiente Parcial" || status == "Recibido" || status == "Cancelado")
			//.NotEmpty().WithMessage("El estatus de orden de compra solo puede ser Pendiente,Pendiente Parcial, Recibido, Cancelado.");
		}
    }

}
