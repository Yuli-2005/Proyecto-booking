using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Aerolinea;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IAerolineaService
    {
        Task<AerolineaResponse> GetByIdAsync(int id);
        Task<IEnumerable<AerolineaResponse>> GetAllAsync();
        Task<AerolineaResponse> CreateAsync(CrearAerolineaRequest request);
        Task UpdateAsync(ActualizarAerolineaRequest request);
        Task DeleteAsync(int id);
    }
}
