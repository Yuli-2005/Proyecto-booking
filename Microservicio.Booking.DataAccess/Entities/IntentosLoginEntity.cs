using System;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class IntentosLoginEntity
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string IpAddress { get; set; }
        public bool Exitoso { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
