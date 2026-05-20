using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class TarifaDataMapper : ITarifaDataMapper
    {
        public TarifaModel ToModel(TarifaEntity entity)
        {
            if (entity == null) return null;
            return new TarifaModel
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                PermiteCambio = entity.PermiteCambio,
                PorcentajeReembolso = entity.PorcentajeReembolso,
                EquipajeMano = entity.EquipajeMano,
                EquipajeBodegaKgs = entity.EquipajeBodegaKgs
            };
        }

        public TarifaEntity ToEntity(TarifaModel model)
        {
            if (model == null) return null;
            return new TarifaEntity
            {
                Id = model.Id,
                Nombre = model.Nombre,
                PermiteCambio = model.PermiteCambio,
                PorcentajeReembolso = model.PorcentajeReembolso,
                EquipajeMano = model.EquipajeMano,
                EquipajeBodegaKgs = model.EquipajeBodegaKgs
            };
        }
    }
}