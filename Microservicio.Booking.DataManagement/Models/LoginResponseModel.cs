namespace Microservicio.Booking.DataManagement.Models
{
    public class LoginResponseModel
    {
        public string Token { get; set; }
        public UsuarioModel Usuario { get; set; }
    }
}
