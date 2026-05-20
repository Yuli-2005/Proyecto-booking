using Microservicio.Booking.Business.DTOs.Usuario;
using Microservicio.Booking.DataAccess.Entities;
using System;

namespace Microservicio.Booking.Business.Mappers
{
    public static class UsuarioBusinessMapper
    {
        public static UsuarioEntity ToEntity(CrearUsuarioRequest request)
        {
            return new UsuarioEntity
            {
                Nombre = request.Nombre,
                Email = request.Email,
                Telefono = request.Telefono,
                Documento = request.Documento,
                Activo = true,
                FechaRegistro = DateTime.UtcNow,
                Rol = string.IsNullOrEmpty(request.Rol) ? "CLIENTE" : request.Rol.ToUpper()
            };
        }

        public static UsuarioResponse ToResponse(UsuarioEntity entity)
        {
            if (entity == null) return null;

            return new UsuarioResponse
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Email = entity.Email,
                Telefono = entity.Telefono,
                Documento = entity.Documento,
                Rol = entity.Rol,
                Activo = entity.Activo,
                FechaRegistro = entity.FechaRegistro,
                UltimoAcceso = entity.UltimoAcceso
            };
        }
    }
}
