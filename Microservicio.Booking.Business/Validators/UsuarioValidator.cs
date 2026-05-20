using FluentValidation;
using Microservicio.Booking.Business.DTOs.Usuario;

namespace Microservicio.Booking.Business.Validators
{
    public class CrearUsuarioValidator : AbstractValidator<CrearUsuarioRequest>
    {
        public CrearUsuarioValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Email inválido");
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres");
        }
    }

    public class ActualizarUsuarioValidator : AbstractValidator<ActualizarUsuarioRequest>
    {
        public ActualizarUsuarioValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID inválido");
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
        }
    }
}
