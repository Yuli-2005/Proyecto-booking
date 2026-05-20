namespace Microservicio.Booking.Business.DTOs.Aerolinea
{
    public class ActualizarAerolineaRequest
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CodigoIata { get; set; }
        public string Pais { get; set; }
    }
}
