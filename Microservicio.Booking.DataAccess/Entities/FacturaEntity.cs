using System;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class FacturaEntity
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public string NumeroFactura { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaEmision { get; set; }
        public string PdfUrl { get; set; }

        public virtual ReservaEntity Reserva { get; set; }
    }
}