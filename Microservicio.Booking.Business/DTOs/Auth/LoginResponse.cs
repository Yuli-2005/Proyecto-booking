namespace Microservicio.Booking.Business.DTOs.Auth
{
    public class LoginResponse
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public string Telefono { get; set; }
        public string Documento { get; set; }
        public System.DateTime FechaRegistro { get; set; }
    }
}
