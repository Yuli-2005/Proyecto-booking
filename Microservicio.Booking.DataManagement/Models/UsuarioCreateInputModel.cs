namespace Microservicio.Booking.DataManagement.Models
{
    public class UsuarioCreateInputModel
    {
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Password { get; set; }
        public string Documento { get; set; }
    }
}
