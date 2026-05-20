using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class ClaseDataMapper : IClaseDataMapper
    {
        public ClaseModel ToModel(ClaseEntity entity)
        {
            if (entity == null) return null;
            return new ClaseModel
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                FactorPrecio = entity.FactorPrecio
            };
        }

        public ClaseEntity ToEntity(ClaseModel model)
        {
            if (model == null) return null;
            return new ClaseEntity
            {
                Id = model.Id,
                Nombre = model.Nombre,
                FactorPrecio = model.FactorPrecio
            };
        }
    }
}