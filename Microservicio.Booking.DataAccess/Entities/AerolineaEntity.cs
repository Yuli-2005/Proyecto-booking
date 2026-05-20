using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class AerolineaEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoIata { get; set; }
        public string Pais { get; set; }

        public virtual ICollection<AvionEntity> Aviones { get; set; }
        public virtual ICollection<VueloEntity> Vuelos { get; set; }
    }
}