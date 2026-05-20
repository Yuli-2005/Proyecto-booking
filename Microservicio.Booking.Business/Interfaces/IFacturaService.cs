using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.Business.DTOs.Factura;

namespace Microservicio.Booking.Business.Interfaces
{
    public interface IFacturaService
    {
        Task<FacturaResponse> GetByIdAsync(int id);
        Task<FacturaResponse> GetByReservaIdAsync(int reservaId);
        Task<IEnumerable<FacturaResponse>> GetAllAsync();
        Task<FacturaResponse> CreateAsync(CrearFacturaRequest request);
        Task UpdateAsync(ActualizarFacturaRequest request);
        Task DeleteAsync(int id);
    }
}
