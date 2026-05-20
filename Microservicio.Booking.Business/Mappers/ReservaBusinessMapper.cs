using System;
using Microservicio.Booking.Business.DTOs.Reserva;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class ReservaBusinessMapper
    {
        public static ReservaEntity ToEntity(CrearReservaRequest request)
        {
            return new ReservaEntity
            {
                CodigoReserva = request.CodigoReserva,
                UsuarioId = request.UsuarioId,
                FechaReserva = request.FechaReserva,
                Estado = request.Estado,
                TotalPrecio = request.TotalPrecio
            };
        }

        public static ReservaResponse ToResponse(ReservaEntity entity)
        {
            if (entity == null) return null;

            return new ReservaResponse
            {
                Id = entity.Id,
                CodigoReserva = entity.CodigoReserva,
                UsuarioId = entity.UsuarioId,
                FechaReserva = entity.FechaReserva,
                Estado = entity.Estado,
                TotalPrecio = entity.TotalPrecio
            };
        }
    }
}
