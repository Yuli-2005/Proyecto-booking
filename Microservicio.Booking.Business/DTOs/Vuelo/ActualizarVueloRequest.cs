using System;
namespace Microservicio.Booking.Business.DTOs.Vuelo
{
    public class ActualizarVueloRequest
    {
        public int Id { get; set; }
        public string NumeroVuelo { get; set; }
        public int AerolineaId { get; set; }
        public int OrigenId { get; set; }
        public int DestinoId { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaLlegada { get; set; }
        public TimeSpan Duracion { get; set; }
        public int AvionId { get; set; }
        public string Estado { get; set; }
    }
}
