using System;
using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class PasajeroEntity
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NumeroDocumento { get; set; }
        public DateTime FechaNacimiento { get; set; }

        public virtual ReservaEntity Reserva { get; set; }
        public virtual ICollection<CheckinEntity> Checkins { get; set; }
    }
}