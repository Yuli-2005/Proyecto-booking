using Microservicio.Booking.Business.DTOs.Aerolinea;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class AerolineaBusinessMapper
    {
        public static AerolineaEntity ToEntity(CrearAerolineaRequest request)
        {
            return new AerolineaEntity
            {
                Nombre = request.Nombre,
                CodigoIata = request.CodigoIata,
                Pais = request.Pais
            };
        }

        public static AerolineaResponse ToResponse(AerolineaEntity entity)
        {
            if (entity == null) return null;

            return new AerolineaResponse
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                CodigoIata = entity.CodigoIata,
                Pais = entity.Pais
            };
        }
    }
}
