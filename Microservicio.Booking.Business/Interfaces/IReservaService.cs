using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Reserva;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IReservaService
    {
        Task<ReservaResponse> GetByIdAsync(int id);
        Task<IEnumerable<ReservaResponse>> GetAllAsync(int? usuarioId = null);
        Task<ReservaResponse> CreateAsync(CrearReservaRequest request);
        Task UpdateAsync(ActualizarReservaRequest request);
        Task DeleteAsync(int id);
    }
}
