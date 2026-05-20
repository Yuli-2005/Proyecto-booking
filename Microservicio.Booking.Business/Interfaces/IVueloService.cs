using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Vuelo;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IVueloService
    {
        Task<VueloResponse> GetByIdAsync(int id);
        Task<IEnumerable<VueloResponse>> GetAllAsync();
        Task<VueloResponse> CreateAsync(CrearVueloRequest request);
        Task UpdateAsync(ActualizarVueloRequest request);
        Task DeleteAsync(int id);
        Task<int> GetCapacidadDisponibleAsync(int vueloId);
    }
}
