using System;
using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class ReservaEntity
    {
        public int Id { get; set; }
        public string CodigoReserva { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaReserva { get; set; }
        public string Estado { get; set; }
        public decimal TotalPrecio { get; set; }

        public virtual UsuarioEntity Usuario { get; set; }
        public virtual ICollection<ReservaDetalleEntity> ReservaDetalles { get; set; }
        public virtual ICollection<PasajeroEntity> Pasajeros { get; set; }
        public virtual FacturaEntity Factura { get; set; }
    }
}