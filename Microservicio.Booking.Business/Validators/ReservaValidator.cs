using FluentValidation;
using Microservicio.Booking.Business.DTOs.Reserva;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearReservaValidator : AbstractValidator<CrearReservaRequest>
    {
        public CrearReservaValidator()
        {
            RuleFor(x => x.CodigoReserva).NotEmpty();
            RuleFor(x => x.UsuarioId).GreaterThan(0);
        }
    }

    public class ActualizarReservaValidator : AbstractValidator<ActualizarReservaRequest>
    {
        public ActualizarReservaValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.CodigoReserva).NotEmpty();
            RuleFor(x => x.UsuarioId).GreaterThan(0);
        }
    }
}
