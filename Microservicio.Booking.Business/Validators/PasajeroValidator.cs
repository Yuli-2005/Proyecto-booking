using FluentValidation;
using Microservicio.Booking.Business.DTOs.Pasajero;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearPasajeroValidator : AbstractValidator<CrearPasajeroRequest>
    {
        public CrearPasajeroValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty();
            RuleFor(x => x.Apellido).NotEmpty();
            RuleFor(x => x.NumeroDocumento).NotEmpty();
        }
    }

    public class ActualizarPasajeroValidator : AbstractValidator<ActualizarPasajeroRequest>
    {
        public ActualizarPasajeroValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.Nombre).NotEmpty();
            RuleFor(x => x.Apellido).NotEmpty();
            RuleFor(x => x.NumeroDocumento).NotEmpty();
        }
    }
}
