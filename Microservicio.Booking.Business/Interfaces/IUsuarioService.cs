using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Usuario;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioResponse> GetByIdAsync(int id);
        Task<IEnumerable<UsuarioResponse>> GetAllAsync();
        Task<UsuarioResponse> CreateAsync(CrearUsuarioRequest request);
        Task UpdateAsync(ActualizarUsuarioRequest request);
        Task DeleteAsync(int id);
    }
}
