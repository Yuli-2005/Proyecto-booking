namespace Microservicio.Booking.Business.DTOs.Clase
{
    public class ActualizarClaseRequest
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal FactorPrecio { get; set; }
    }
}
