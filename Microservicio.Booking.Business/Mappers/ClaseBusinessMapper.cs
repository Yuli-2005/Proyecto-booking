using Microservicio.Booking.Business.DTOs.Clase;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class ClaseBusinessMapper
    {
        public static ClaseEntity ToEntity(CrearClaseRequest request)
        {
            return new ClaseEntity
            {
                Nombre = request.Nombre,
                FactorPrecio = request.FactorPrecio
            };
        }

        public static ClaseResponse ToResponse(ClaseEntity entity)
        {
            if (entity == null) return null;

            return new ClaseResponse
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                FactorPrecio = entity.FactorPrecio
            };
        }
    }
}
