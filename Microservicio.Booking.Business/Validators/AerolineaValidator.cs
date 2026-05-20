using FluentValidation;
using Microservicio.Booking.Business.DTOs.Aerolinea;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearAerolineaValidator : AbstractValidator<CrearAerolineaRequest>
    {
        public CrearAerolineaValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
            RuleFor(x => x.CodigoIata).NotEmpty().Length(2, 3).WithMessage("El código IATA debe tener entre 2 y 3 caracteres");
        }
    }

    public class ActualizarAerolineaValidator : AbstractValidator<ActualizarAerolineaRequest>
    {
        public ActualizarAerolineaValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
            RuleFor(x => x.CodigoIata).NotEmpty().Length(2, 3).WithMessage("El código IATA debe tener entre 2 y 3 caracteres");
        }
    }
}
