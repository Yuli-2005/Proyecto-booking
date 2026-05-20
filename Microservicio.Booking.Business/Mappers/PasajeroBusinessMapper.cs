using System;
using Microservicio.Booking.Business.DTOs.Pasajero;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class PasajeroBusinessMapper
    {
        public static PasajeroEntity ToEntity(CrearPasajeroRequest request)
        {
            return new PasajeroEntity
            {
                ReservaId = request.ReservaId,
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                NumeroDocumento = request.NumeroDocumento,
                FechaNacimiento = request.FechaNacimiento
            };
        }

        public static PasajeroResponse ToResponse(PasajeroEntity entity)
        {
            if (entity == null) return null;

            return new PasajeroResponse
            {
                Id = entity.Id,
                ReservaId = entity.ReservaId,
                Nombre = entity.Nombre,
                Apellido = entity.Apellido,
                NumeroDocumento = entity.NumeroDocumento,
                FechaNacimiento = entity.FechaNacimiento
            };
        }
    }
}
