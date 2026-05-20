using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.ReservaDetalle;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IReservaDetalleService
    {
        Task<ReservaDetalleResponse> GetByIdAsync(int id);
        Task<IEnumerable<ReservaDetalleResponse>> GetAllAsync();
        Task<ReservaDetalleResponse> CreateAsync(CrearReservaDetalleRequest request);
        Task UpdateAsync(ActualizarReservaDetalleRequest request);
        Task DeleteAsync(int id);
    }
}
