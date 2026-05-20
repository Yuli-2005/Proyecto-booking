using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Auth;
using Microservicio.Booking.Business.DTOs.Usuario;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IAuthService
    {
        Task<UsuarioResponse> RegisterAsync(CrearUsuarioRequest request);
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}
