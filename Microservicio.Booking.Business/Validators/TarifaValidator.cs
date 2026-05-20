using FluentValidation;
using Microservicio.Booking.Business.DTOs.Tarifa;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearTarifaValidator : AbstractValidator<CrearTarifaRequest>
    {
        public CrearTarifaValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty();
        }
    }

    public class ActualizarTarifaValidator : AbstractValidator<ActualizarTarifaRequest>
    {
        public ActualizarTarifaValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.Nombre).NotEmpty();
        }
    }
}
