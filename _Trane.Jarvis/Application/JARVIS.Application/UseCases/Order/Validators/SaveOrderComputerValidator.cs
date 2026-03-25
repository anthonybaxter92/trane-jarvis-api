using FluentValidation;
using JARVIS.Shared.Requests;
using System.Xml.Linq;

namespace JARVIS.Application.UseCases.Order.Validators;

    
public class SaveOrderComputerValidator : AbstractValidator<SaveOrderComputerRequest>
{
	public SaveOrderComputerValidator()
	{
		//RuleFor(x => x.OrderId)
		// .GreaterThan(0).WithMessage("El número de orden es obligatorio.");

		//RuleFor(order => order.OrderDate)
		//	.NotEmpty().WithMessage("La fecha de la orden no puede estar vacía.")
		//	.GreaterThan(DateTime.Now).WithMessage("La fecha de la orden no puede ser en el pasado.");

		//RuleFor(x => x.Request)
		//	.NotEmpty().WithMessage("El pedido es obligatorio.");

		//RuleFor(x => x.PcTypeName)
		//	.NotEmpty().WithMessage("El tipo de computadora es obligatorio.");

		//RuleFor(x => x.ReplacedAssetTag)
		//	.NotEmpty().WithMessage("El AssetTag de reemplazo es obligatorio.");

		//RuleFor(order => order.Eta)
		//	.NotEmpty().WithMessage("La Fecha estimada de entrega no puede estar vacía.")
		//	.GreaterThan(DateTime.Now).WithMessage("La Fecha estimada de entrega no puede ser en el pasado.");

		//RuleFor(x => x.Quantity)
		//	.GreaterThan(0).WithMessage("El Cantidad debe ser mayor a cero.")
		//	.InclusiveBetween(1, 1000).WithMessage("La cantidad debe estar entre 1 y 1000.");

		//RuleFor(order => order.Ritm)
		//	.NotNull().WithMessage("La lista de Ritm no puede ser nula.")
		//	.Must((order, ritm) => ritm.Count == order.Quantity)
		//	.WithMessage(order => $"El número de Ritm ({order.Ritm?.Count ?? 0}) debe ser igual a la cantidad especificada ({order.Quantity}).");

		//RuleFor(x => x.UnitCost)
		//	.GreaterThan(0).WithMessage("El costo unidad debe ser mayor a cero.");

		//RuleFor(x => x.TotalCost)
		//	.GreaterThan(0).WithMessage("El total unidad debe ser mayor a cero.");

		//RuleFor(order => order.TotalCost)
		//	.Equal(order => order.Quantity * order.UnitCost)
		//	.WithMessage(order => $"El costo total ({order.TotalCost}) debe ser igual a la cantidad ({order.Quantity}) multiplicada por el costo unitario ({order.UnitCost}).");

		//RuleForEach(order => order.Ritm).ChildRules(ritm =>
		//{
		//	ritm.RuleFor(r => r.RitmName)
		//		.NotEmpty().WithMessage("El nombre del Ritm no puede estar vacío.")
		//		.MaximumLength(100).WithMessage("El nombre del Ritm no puede tener más de 100 caracteres.");
		//});

        //RuleFor(m => m).MustAsync(validar).WithMessage("ConfigConstants.PrevAdvancesValidationMessage");



    }

    //private async Task<bool> validar(CreateOrderComputerRequest request, CancellationToken cancellationToken)
    //{

    //    //request.Quantity == request.Ritm.Count

    //    //if (string.IsNullOrEmpty(result))
    //    //    return true;
    //    //else
    //    //    return false;
    //}

}
