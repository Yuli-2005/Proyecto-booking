using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IReservaDetalleDataService
    {
        Task<ReservaDetalleModel> GetByIdAsync(int id);
        Task<IEnumerable<ReservaDetalleModel>> GetAllAsync();
        Task<PagedResult<ReservaDetalleModel>> GetPagedAsync(ReservaDetalleFiltroModel filtro, int pageNumber, int pageSize);
        Task<ReservaDetalleModel> AddAsync(ReservaDetalleModel model);
        Task UpdateAsync(ReservaDetalleModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<ReservaDetalleModel>> GetByReservaIdAsync(int reservaId);
        Task<IEnumerable<ReservaDetalleModel>> GetByVueloIdAsync(int vueloId);
    }
}