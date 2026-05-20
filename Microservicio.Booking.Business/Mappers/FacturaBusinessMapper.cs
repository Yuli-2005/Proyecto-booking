using System;
using Microservicio.Booking.Business.DTOs.Factura;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.Business.Mappers
{
    public static class FacturaBusinessMapper
    {
        public static FacturaEntity ToEntity(CrearFacturaRequest request)
        {
            return new FacturaEntity
            {
                ReservaId = request.ReservaId,
                NumeroFactura = request.NumeroFactura,
                Monto = request.Monto,
                FechaEmision = request.FechaEmision,
                PdfUrl = request.PdfUrl
            };
        }

        public static FacturaResponse ToResponse(FacturaEntity entity)
        {
            if (entity == null) return null;

            return new FacturaResponse
            {
                Id = entity.Id,
                ReservaId = entity.ReservaId,
                NumeroFactura = entity.NumeroFactura,
                Monto = entity.Monto,
                FechaEmision = entity.FechaEmision,
                PdfUrl = entity.PdfUrl
            };
        }
    }
}
