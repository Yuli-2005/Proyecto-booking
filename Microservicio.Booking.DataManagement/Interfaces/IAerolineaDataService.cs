using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IAerolineaDataService
    {
        Task<AerolineaModel> GetByIdAsync(int id);
        Task<IEnumerable<AerolineaModel>> GetAllAsync();
        Task<PagedResult<AerolineaModel>> GetPagedAsync(AerolineaFiltroModel filtro, int pageNumber, int pageSize);
        Task<AerolineaModel> AddAsync(AerolineaModel model);
        Task UpdateAsync(AerolineaModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<AerolineaModel> GetByCodigoIataAsync(string codigoIata);
        Task<IEnumerable<AerolineaModel>> GetByPaisAsync(string pais);
    }
}