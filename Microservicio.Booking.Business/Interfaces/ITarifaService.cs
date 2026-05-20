using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Tarifa;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface ITarifaService
    {
        Task<TarifaResponse> GetByIdAsync(int id);
        Task<IEnumerable<TarifaResponse>> GetAllAsync();
        Task<TarifaResponse> CreateAsync(CrearTarifaRequest request);
        Task UpdateAsync(ActualizarTarifaRequest request);
        Task DeleteAsync(int id);
    }
}
