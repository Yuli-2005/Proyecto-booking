using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class AerolineaDataMapper : IAerolineaDataMapper
    {
        public AerolineaModel ToModel(AerolineaEntity entity)
        {
            if (entity == null) return null;
            return new AerolineaModel
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                CodigoIata = entity.CodigoIata,
                Pais = entity.Pais
            };
        }

        public AerolineaEntity ToEntity(AerolineaModel model)
        {
            if (model == null) return null;
            return new AerolineaEntity
            {
                Id = model.Id,
                Nombre = model.Nombre,
                CodigoIata = model.CodigoIata,
                Pais = model.Pais
            };
        }
    }
}