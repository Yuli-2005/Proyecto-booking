using FluentValidation;
using Microservicio.Booking.Business.DTOs.Factura;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearFacturaValidator : AbstractValidator<CrearFacturaRequest>
    {
        public CrearFacturaValidator()
        {
            RuleFor(x => x.ReservaId).GreaterThan(0);
            RuleFor(x => x.NumeroFactura).NotEmpty();
        }
    }

    public class ActualizarFacturaValidator : AbstractValidator<ActualizarFacturaRequest>
    {
        public ActualizarFacturaValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.ReservaId).GreaterThan(0);
            RuleFor(x => x.NumeroFactura).NotEmpty();
        }
    }
}
