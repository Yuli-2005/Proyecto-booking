using Microservicio.Booking.Business.DTOs.Tarifa;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class TarifaBusinessMapper
    {
        public static TarifaEntity ToEntity(CrearTarifaRequest request)
        {
            return new TarifaEntity
            {
                Nombre = request.Nombre,
                PermiteCambio = request.PermiteCambio,
                PorcentajeReembolso = request.PorcentajeReembolso,
                EquipajeMano = request.EquipajeMano,
                EquipajeBodegaKgs = request.EquipajeBodegaKgs
            };
        }

        public static TarifaResponse ToResponse(TarifaEntity entity)
        {
            if (entity == null) return null;

            return new TarifaResponse
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                PermiteCambio = entity.PermiteCambio,
                PorcentajeReembolso = entity.PorcentajeReembolso,
                EquipajeMano = entity.EquipajeMano,
                EquipajeBodegaKgs = entity.EquipajeBodegaKgs
            };
        }
    }
}
