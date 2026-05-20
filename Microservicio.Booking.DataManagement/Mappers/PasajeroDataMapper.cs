using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class PasajeroDataMapper : IPasajeroDataMapper
    {
        public PasajeroModel ToModel(PasajeroEntity entity)
        {
            if (entity == null) return null;
            return new PasajeroModel
            {
                Id = entity.Id,
                ReservaId = entity.ReservaId,
                Nombre = entity.Nombre,
                Apellido = entity.Apellido,
                NumeroDocumento = entity.NumeroDocumento,
                FechaNacimiento = entity.FechaNacimiento
            };
        }

        public PasajeroEntity ToEntity(PasajeroModel model)
        {
            if (model == null) return null;
            return new PasajeroEntity
            {
                Id = model.Id,
                ReservaId = model.ReservaId,
                Nombre = model.Nombre,
                Apellido = model.Apellido,
                NumeroDocumento = model.NumeroDocumento,
                FechaNacimiento = model.FechaNacimiento
            };
        }
    }
}