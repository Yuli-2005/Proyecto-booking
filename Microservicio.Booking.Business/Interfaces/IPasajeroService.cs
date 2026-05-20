using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Pasajero;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IPasajeroService
    {
        Task<PasajeroResponse> GetByIdAsync(int id);
        Task<IEnumerable<PasajeroResponse>> GetAllAsync();
        Task<PasajeroResponse> CreateAsync(CrearPasajeroRequest request);
        Task UpdateAsync(ActualizarPasajeroRequest request);
        Task DeleteAsync(int id);
    }
}
