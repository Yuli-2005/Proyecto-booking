using System;
using Microservicio.Booking.Business.DTOs.Checkin;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class CheckinBusinessMapper
    {
        public static CheckinEntity ToEntity(CrearCheckinRequest request)
        {
            return new CheckinEntity
            {
                ReservaDetalleId = request.ReservaDetalleId,
                PasajeroId = request.PasajeroId,
                HoraCheckin = request.HoraCheckin,
                Metodo = request.Metodo,
                Estado = request.Estado
            };
        }

        public static CheckinResponse ToResponse(CheckinEntity entity)
        {
            if (entity == null) return null;

            return new CheckinResponse
            {
                Id = entity.Id,
                ReservaDetalleId = entity.ReservaDetalleId,
                PasajeroId = entity.PasajeroId,
                HoraCheckin = entity.HoraCheckin,
                Metodo = entity.Metodo,
                Estado = entity.Estado
            };
        }
    }
}
