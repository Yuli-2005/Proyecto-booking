using FluentValidation;
using Microservicio.Booking.Business.DTOs.Avion;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearAvionValidator : AbstractValidator<CrearAvionRequest>
    {
        public CrearAvionValidator()
        {
            RuleFor(x => x.Matricula).NotEmpty().WithMessage("La matrícula es obligatoria");
            RuleFor(x => x.Modelo).NotEmpty().WithMessage("El modelo es obligatorio");
            RuleFor(x => x.CapacidadTotal).GreaterThan(0).WithMessage("La capacidad debe ser mayor a 0");
            RuleFor(x => x.AerolineaId).GreaterThan(0).WithMessage("El ID de aerolínea es obligatorio");
        }
    }

    public class ActualizarAvionValidator : AbstractValidator<ActualizarAvionRequest>
    {
        public ActualizarAvionValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.Matricula).NotEmpty().WithMessage("La matrícula es obligatoria");
            RuleFor(x => x.Modelo).NotEmpty().WithMessage("El modelo es obligatorio");
            RuleFor(x => x.CapacidadTotal).GreaterThan(0).WithMessage("La capacidad debe ser mayor a 0");
            RuleFor(x => x.AerolineaId).GreaterThan(0).WithMessage("El ID de aerolínea es obligatorio");
        }
    }
}
