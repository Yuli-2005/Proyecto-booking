using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class FacturaDataMapper : IFacturaDataMapper
    {
        public FacturaModel ToModel(FacturaEntity entity)
        {
            if (entity == null) return null;
            return new FacturaModel
            {
                Id = entity.Id,
                ReservaId = entity.ReservaId,
                NumeroFactura = entity.NumeroFactura,
                Monto = entity.Monto,
                FechaEmision = entity.FechaEmision,
                PdfUrl = entity.PdfUrl
            };
        }

        public FacturaEntity ToEntity(FacturaModel model)
        {
            if (model == null) return null;
            return new FacturaEntity
            {
                Id = model.Id,
                ReservaId = model.ReservaId,
                NumeroFactura = model.NumeroFactura,
                Monto = model.Monto,
                FechaEmision = model.FechaEmision,
                PdfUrl = model.PdfUrl
            };
        }
    }
}