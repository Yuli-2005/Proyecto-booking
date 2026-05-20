using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class TarifaEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool PermiteCambio { get; set; }
        public decimal PorcentajeReembolso { get; set; }
        public bool EquipajeMano { get; set; }
        public int EquipajeBodegaKgs { get; set; }

        public virtual ICollection<ReservaDetalleEntity> ReservaDetalles { get; set; }
    }
}