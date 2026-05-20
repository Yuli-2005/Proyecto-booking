namespace Microservicio.Booking.Business.DTOs.Avion
{
    public class ActualizarAvionRequest
    {
        public int Id { get; set; }
        public string Matricula { get; set; }
        public string Modelo { get; set; }
        public int CapacidadTotal { get; set; }
        public int AerolineaId { get; set; }
    }
}
