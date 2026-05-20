using Microservicio.Booking.Business.DTOs.ReservaDetalle;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class ReservaDetalleBusinessMapper
    {
        public static ReservaDetalleEntity ToEntity(CrearReservaDetalleRequest request)
        {
            return new ReservaDetalleEntity
            {
                ReservaId = request.ReservaId,
                VueloId = request.VueloId,
                ClaseId = request.ClaseId,
                TarifaId = request.TarifaId,
                PrecioPagado = request.PrecioPagado
            };
        }

        public static ReservaDetalleResponse ToResponse(ReservaDetalleEntity entity)
        {
            if (entity == null) return null;

            return new ReservaDetalleResponse
            {
                Id = entity.Id,
                ReservaId = entity.ReservaId,
                VueloId = entity.VueloId,
                ClaseId = entity.ClaseId,
                TarifaId = entity.TarifaId,
                PrecioPagado = entity.PrecioPagado
            };
        }
    }
}
