using FluentValidation;
using Microservicio.Booking.Business.DTOs.ReservaDetalle;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearReservaDetalleValidator : AbstractValidator<CrearReservaDetalleRequest>
    {
        public CrearReservaDetalleValidator()
        {
            RuleFor(x => x.ReservaId).GreaterThan(0);
            RuleFor(x => x.VueloId).GreaterThan(0);
        }
    }

    public class ActualizarReservaDetalleValidator : AbstractValidator<ActualizarReservaDetalleRequest>
    {
        public ActualizarReservaDetalleValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.ReservaId).GreaterThan(0);
            RuleFor(x => x.VueloId).GreaterThan(0);
        }
    }
}
