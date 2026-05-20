using System;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class CheckinEntity
    {
        public int Id { get; set; }
        public int ReservaDetalleId { get; set; }
        public int PasajeroId { get; set; }
        public DateTime HoraCheckin { get; set; }
        public string Metodo { get; set; }
        public string Estado { get; set; }

        public virtual ReservaDetalleEntity ReservaDetalle { get; set; }
        public virtual PasajeroEntity Pasajero { get; set; }
    }
}