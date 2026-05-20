using FluentValidation;
using Microservicio.Booking.Business.DTOs.Clase;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearClaseValidator : AbstractValidator<CrearClaseRequest>
    {
        public CrearClaseValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty();
            RuleFor(x => x.FactorPrecio).GreaterThan(0);
        }
    }

    public class ActualizarClaseValidator : AbstractValidator<ActualizarClaseRequest>
    {
        public ActualizarClaseValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.Nombre).NotEmpty();
            RuleFor(x => x.FactorPrecio).GreaterThan(0);
        }
    }
}
