using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class CheckinDataMapper : ICheckinDataMapper
    {
        public CheckinModel ToModel(CheckinEntity entity)
        {
            if (entity == null) return null;
            return new CheckinModel
            {
                Id = entity.Id,
                ReservaDetalleId = entity.ReservaDetalleId,
                PasajeroId = entity.PasajeroId,
                PasajeroNombre = entity.Pasajero?.Nombre,
                PasajeroApellido = entity.Pasajero?.Apellido,
                HoraCheckin = entity.HoraCheckin,
                Metodo = entity.Metodo,
                Estado = entity.Estado
            };
        }

        public CheckinEntity ToEntity(CheckinModel model)
        {
            if (model == null) return null;
            return new CheckinEntity
            {
                Id = model.Id,
                ReservaDetalleId = model.ReservaDetalleId,
                PasajeroId = model.PasajeroId,
                HoraCheckin = model.HoraCheckin,
                Metodo = model.Metodo,
                Estado = model.Estado
            };
        }
    }
}