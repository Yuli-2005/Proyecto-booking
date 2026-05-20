using Microservicio.Booking.Business.DTOs.Avion;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class AvionBusinessMapper
    {
        public static AvionEntity ToEntity(CrearAvionRequest request)
        {
            return new AvionEntity
            {
                Matricula = request.Matricula,
                Modelo = request.Modelo,
                CapacidadTotal = request.CapacidadTotal,
                AerolineaId = request.AerolineaId
            };
        }

        public static AvionResponse ToResponse(AvionEntity entity)
        {
            if (entity == null) return null;

            return new AvionResponse
            {
                Id = entity.Id,
                Matricula = entity.Matricula,
                Modelo = entity.Modelo,
                CapacidadTotal = entity.CapacidadTotal,
                AerolineaId = entity.AerolineaId
            };
        }
    }
}
