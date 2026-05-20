using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class AvionEntity
    {
        public int Id { get; set; }
        public string Matricula { get; set; }
        public string Modelo { get; set; }
        public int CapacidadTotal { get; set; }
        public int AerolineaId { get; set; }

        public virtual AerolineaEntity Aerolinea { get; set; }
        public virtual ICollection<VueloEntity> Vuelos { get; set; }
    }
}