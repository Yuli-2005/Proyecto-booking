using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class AvionDataMapper : IAvionDataMapper
    {
        public AvionModel ToModel(AvionEntity entity)
        {
            if (entity == null) return null;
            return new AvionModel
            {
                Id = entity.Id,
                Matricula = entity.Matricula,
                Modelo = entity.Modelo,
                CapacidadTotal = entity.CapacidadTotal,
                AerolineaId = entity.AerolineaId,
                AerolineaNombre = entity.Aerolinea?.Nombre
            };
        }

        public AvionEntity ToEntity(AvionModel model)
        {
            if (model == null) return null;
            return new AvionEntity
            {
                Id = model.Id,
                Matricula = model.Matricula,
                Modelo = model.Modelo,
                CapacidadTotal = model.CapacidadTotal,
                AerolineaId = model.AerolineaId
            };
        }
    }
}