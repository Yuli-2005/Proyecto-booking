using FluentValidation;
using Microservicio.Booking.Business.DTOs.Aeropuerto;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearAeropuertoValidator : AbstractValidator<CrearAeropuertoRequest>
    {
        public CrearAeropuertoValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
            RuleFor(x => x.CodigoIata).NotEmpty().Length(3).WithMessage("El código IATA debe tener exactamente 3 caracteres");
            RuleFor(x => x.Ciudad).NotEmpty().WithMessage("La ciudad es obligatoria");
        }
    }

    public class ActualizarAeropuertoValidator : AbstractValidator<ActualizarAeropuertoRequest>
    {
        public ActualizarAeropuertoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
            RuleFor(x => x.CodigoIata).NotEmpty().Length(3).WithMessage("El código IATA debe tener exactamente 3 caracteres");
        }
    }
}
