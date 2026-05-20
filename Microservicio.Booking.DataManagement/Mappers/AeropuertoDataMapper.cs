using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class AeropuertoDataMapper : IAeropuertoDataMapper
    {
        public AeropuertoModel ToModel(AeropuertoEntity entity)
        {
            if (entity == null) return null;
            return new AeropuertoModel
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                CodigoIata = entity.CodigoIata,
                Ciudad = entity.Ciudad,
                Pais = entity.Pais
            };
        }

        public AeropuertoEntity ToEntity(AeropuertoModel model)
        {
            if (model == null) return null;
            return new AeropuertoEntity
            {
                Id = model.Id,
                Nombre = model.Nombre,
                CodigoIata = model.CodigoIata,
                Ciudad = model.Ciudad,
                Pais = model.Pais
            };
        }
    }
}