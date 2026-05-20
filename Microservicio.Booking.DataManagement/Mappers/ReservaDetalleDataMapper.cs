using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class ReservaDetalleDataMapper : IReservaDetalleDataMapper
    {
        public ReservaDetalleModel ToModel(ReservaDetalleEntity entity)
        {
            if (entity == null) return null;
            return new ReservaDetalleModel
            {
                Id = entity.Id,
                ReservaId = entity.ReservaId,
                VueloId = entity.VueloId,
                VueloNumero = entity.Vuelo?.NumeroVuelo,
                ClaseId = entity.ClaseId,
                ClaseNombre = entity.Clase?.Nombre,
                TarifaId = entity.TarifaId,
                TarifaNombre = entity.Tarifa?.Nombre,
                PrecioPagado = entity.PrecioPagado
            };
        }

        public ReservaDetalleEntity ToEntity(ReservaDetalleModel model)
        {
            if (model == null) return null;
            return new ReservaDetalleEntity
            {
                Id = model.Id,
                ReservaId = model.ReservaId,
                VueloId = model.VueloId,
                ClaseId = model.ClaseId,
                TarifaId = model.TarifaId,
                PrecioPagado = model.PrecioPagado
            };
        }
    }
}