namespace Microservicio.Booking.Business.DTOs.Usuario
{
    public class ActualizarUsuarioRequest
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Documento { get; set; }
    }
}
