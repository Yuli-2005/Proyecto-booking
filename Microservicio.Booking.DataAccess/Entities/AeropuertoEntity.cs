using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class AeropuertoEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoIata { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }

        public virtual ICollection<VueloEntity> VuelosOrigen { get; set; }
        public virtual ICollection<VueloEntity> VuelosDestino { get; set; }
    }
}