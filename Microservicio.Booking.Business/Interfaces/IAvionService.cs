using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Avion;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IAvionService
    {
        Task<AvionResponse> GetByIdAsync(int id);
        Task<IEnumerable<AvionResponse>> GetAllAsync();
        Task<AvionResponse> CreateAsync(CrearAvionRequest request);
        Task UpdateAsync(ActualizarAvionRequest request);
        Task DeleteAsync(int id);
    }
}
