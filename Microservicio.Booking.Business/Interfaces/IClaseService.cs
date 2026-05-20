using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Clase;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IClaseService
    {
        Task<ClaseResponse> GetByIdAsync(int id);
        Task<IEnumerable<ClaseResponse>> GetAllAsync();
        Task<ClaseResponse> CreateAsync(CrearClaseRequest request);
        Task UpdateAsync(ActualizarClaseRequest request);
        Task DeleteAsync(int id);
    }
}
