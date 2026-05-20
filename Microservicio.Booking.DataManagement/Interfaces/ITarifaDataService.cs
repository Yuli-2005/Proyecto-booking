using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface ITarifaDataService
    {
        Task<TarifaModel> GetByIdAsync(int id);
        Task<IEnumerable<TarifaModel>> GetAllAsync();
        Task<PagedResult<TarifaModel>> GetPagedAsync(TarifaFiltroModel filtro, int pageNumber, int pageSize);
        Task<TarifaModel> AddAsync(TarifaModel model);
        Task UpdateAsync(TarifaModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<TarifaModel> GetByNombreAsync(string nombre);
    }
}