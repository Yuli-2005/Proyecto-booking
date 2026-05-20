using System;
namespace Microservicio.Booking.Business.DTOs.Factura
{
    public class CrearFacturaRequest
    {
        public int ReservaId { get; set; }
        public string NumeroFactura { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaEmision { get; set; }
        public string PdfUrl { get; set; }
    }
}
