using System;
namespace Microservicio.Booking.Business.DTOs.Checkin
{
    public class ActualizarCheckinRequest
    {
        public int Id { get; set; }
        public int ReservaDetalleId { get; set; }
        public int PasajeroId { get; set; }
        public DateTime HoraCheckin { get; set; }
        public string Metodo { get; set; }
        public string Estado { get; set; }
    }
}
