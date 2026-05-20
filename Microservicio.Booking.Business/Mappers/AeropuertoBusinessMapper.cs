using Microservicio.Booking.Business.DTOs.Aeropuerto;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class AeropuertoBusinessMapper
    {
        public static AeropuertoEntity ToEntity(CrearAeropuertoRequest request)
        {
            return new AeropuertoEntity
            {
                Nombre = request.Nombre,
                CodigoIata = request.CodigoIata,
                Ciudad = request.Ciudad,
                Pais = request.Pais
            };
        }

        public static AeropuertoResponse ToResponse(AeropuertoEntity entity)
        {
            if (entity == null) return null;

            return new AeropuertoResponse
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                CodigoIata = entity.CodigoIata,
                Ciudad = entity.Ciudad,
                Pais = entity.Pais
            };
        }
    }
}
