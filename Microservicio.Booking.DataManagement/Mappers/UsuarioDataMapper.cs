using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class UsuarioDataMapper : IUsuarioDataMapper
    {
        public UsuarioModel ToModel(UsuarioEntity entity)
        {
            if (entity == null) return null;
            return new UsuarioModel
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Email = entity.Email,
                Telefono = entity.Telefono,
                Password = entity.Password,
                Documento = entity.Documento,
                Rol = entity.Rol,
                FechaRegistro = entity.FechaRegistro,
                UltimoAcceso = entity.UltimoAcceso,
                Activo = entity.Activo
            };
        }

        public UsuarioEntity ToEntity(UsuarioModel model)
        {
            if (model == null) return null;
            return new UsuarioEntity
            {
                Id = model.Id,
                Nombre = model.Nombre,
                Email = model.Email,
                Telefono = model.Telefono,
                Password = model.Password,
                Documento = model.Documento,
                Rol = model.Rol,
                FechaRegistro = model.FechaRegistro,
                UltimoAcceso = model.UltimoAcceso,
                Activo = model.Activo
            };
        }
    }
}