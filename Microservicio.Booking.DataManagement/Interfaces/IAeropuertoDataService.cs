using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IAeropuertoDataService
    {
        Task<AeropuertoModel> GetByIdAsync(int id);
        Task<IEnumerable<AeropuertoModel>> GetAllAsync();
        Task<PagedResult<AeropuertoModel>> GetPagedAsync(AeropuertoFiltroModel filtro, int pageNumber, int pageSize);
        Task<AeropuertoModel> AddAsync(AeropuertoModel model);
        Task UpdateAsync(AeropuertoModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<AeropuertoModel> GetByCodigoIataAsync(string codigoIata);
        Task<IEnumerable<AeropuertoModel>> GetByCiudadAsync(string ciudad);
        Task<IEnumerable<AeropuertoModel>> GetByPaisAsync(string pais);
    }
}