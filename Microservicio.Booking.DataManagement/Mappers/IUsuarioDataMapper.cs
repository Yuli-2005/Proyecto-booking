using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IUsuarioDataMapper
    {
        UsuarioModel ToModel(UsuarioEntity entity);
        UsuarioEntity ToEntity(UsuarioModel model);
    }
}