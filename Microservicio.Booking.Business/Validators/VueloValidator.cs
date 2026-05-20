using FluentValidation;
using Microservicio.Booking.Business.DTOs.Vuelo;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearVueloValidator : AbstractValidator<CrearVueloRequest>
    {
        public CrearVueloValidator()
        {
            RuleFor(x => x.NumeroVuelo).NotEmpty();
            RuleFor(x => x.AerolineaId).GreaterThan(0);
            RuleFor(x => x.OrigenId).GreaterThan(0);
            RuleFor(x => x.DestinoId).GreaterThan(0);
            RuleFor(x => x.AvionId).GreaterThan(0);
        }
    }

    public class ActualizarVueloValidator : AbstractValidator<ActualizarVueloRequest>
    {
        public ActualizarVueloValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.NumeroVuelo).NotEmpty();
            RuleFor(x => x.AerolineaId).GreaterThan(0);
            RuleFor(x => x.OrigenId).GreaterThan(0);
            RuleFor(x => x.DestinoId).GreaterThan(0);
            RuleFor(x => x.AvionId).GreaterThan(0);
        }
    }
}
