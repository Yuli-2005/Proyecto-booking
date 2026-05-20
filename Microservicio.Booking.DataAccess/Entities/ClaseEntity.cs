using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class ClaseEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal FactorPrecio { get; set; }

        public virtual ICollection<ReservaDetalleEntity> ReservaDetalles { get; set; }
    }
}