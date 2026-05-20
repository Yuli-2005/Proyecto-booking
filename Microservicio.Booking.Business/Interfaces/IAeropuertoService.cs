using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Aeropuerto;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IAeropuertoService
    {
        Task<AeropuertoResponse> GetByIdAsync(int id);
        Task<IEnumerable<AeropuertoResponse>> GetAllAsync();
        Task<AeropuertoResponse> CreateAsync(CrearAeropuertoRequest request);
        Task UpdateAsync(ActualizarAeropuertoRequest request);
        Task DeleteAsync(int id);
    }
}
