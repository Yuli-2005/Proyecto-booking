using System;
namespace Microservicio.Booking.Business.DTOs.Pasajero
{
    public class ActualizarPasajeroRequest
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NumeroDocumento { get; set; }
        public DateTime FechaNacimiento { get; set; }
    }
}
