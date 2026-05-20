using FluentValidation;
using Microservicio.Booking.Business.DTOs.Checkin;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearCheckinValidator : AbstractValidator<CrearCheckinRequest>
    {
        public CrearCheckinValidator()
        {
            RuleFor(x => x.ReservaDetalleId).GreaterThan(0);
            RuleFor(x => x.PasajeroId).GreaterThan(0);
        }
    }

    public class ActualizarCheckinValidator : AbstractValidator<ActualizarCheckinRequest>
    {
        public ActualizarCheckinValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.ReservaDetalleId).GreaterThan(0);
            RuleFor(x => x.PasajeroId).GreaterThan(0);
        }
    }
}
