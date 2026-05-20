using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IFacturaDataService
    {
        Task<FacturaModel> GetByIdAsync(int id);
        Task<PagedResult<FacturaModel>> GetPagedAsync(FacturaFiltroModel filtro, int pageNumber, int pageSize);
        Task<FacturaModel> AddAsync(FacturaModel model);
        Task UpdateAsync(FacturaModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<FacturaModel> GetByReservaIdAsync(int reservaId);
        Task<FacturaModel> GetByNumeroFacturaAsync(string numeroFactura);
        Task<bool> NumeroFacturaExistsAsync(string numeroFactura);
        Task<FacturaModel> GenerarFacturaAsync(int reservaId);
    }
}