using System;
using Microservicio.Booking.Business.DTOs.Vuelo;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class VueloBusinessMapper
    {
        public static VueloEntity ToEntity(CrearVueloRequest request)
        {
            return new VueloEntity
            {
                NumeroVuelo = request.NumeroVuelo,
                AerolineaId = request.AerolineaId,
                OrigenId = request.OrigenId,
                DestinoId = request.DestinoId,
                FechaSalida = request.FechaSalida,
                FechaLlegada = request.FechaLlegada,
                Duracion = request.Duracion,
                AvionId = request.AvionId,
                Estado = request.Estado
            };
        }

        public static VueloResponse ToResponse(VueloEntity entity)
        {
            if (entity == null) return null;

            return new VueloResponse
            {
                Id = entity.Id,
                NumeroVuelo = entity.NumeroVuelo,
                AerolineaId = entity.AerolineaId,
                OrigenId = entity.OrigenId,
                DestinoId = entity.DestinoId,
                FechaSalida = entity.FechaSalida,
                FechaLlegada = entity.FechaLlegada,
                Duracion = entity.Duracion,
                AvionId = entity.AvionId,
                Estado = entity.Estado
            };
        }
    }
}
