namespace Microservicio.Booking.Business.DTOs.Aeropuerto
{
    public class ActualizarAeropuertoRequest
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoIata { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }
    }
}
