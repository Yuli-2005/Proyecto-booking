using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IPasajeroDataService
    {
        Task<PasajeroModel> GetByIdAsync(int id);
        Task<IEnumerable<PasajeroModel>> GetAllAsync();
        Task<PagedResult<PasajeroModel>> GetPagedAsync(PasajeroFiltroModel filtro, int pageNumber, int pageSize);
        Task<PasajeroModel> AddAsync(PasajeroModel model);
        Task UpdateAsync(PasajeroModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<PasajeroModel>> GetByReservaIdAsync(int reservaId);
        Task<PasajeroModel> GetByDocumentoAsync(string numeroDocumento);
    }
}