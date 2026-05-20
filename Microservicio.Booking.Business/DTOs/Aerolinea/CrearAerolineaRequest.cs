namespace Microservicio.Booking.Business.DTOs.Aerolinea
{
    public class CrearAerolineaRequest
    {
        public string Nombre { get; set; }
        public string CodigoIata { get; set; }
        public string Pais { get; set; }
    }
}
