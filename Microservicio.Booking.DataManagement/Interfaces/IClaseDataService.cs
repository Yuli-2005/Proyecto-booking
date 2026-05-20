using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IClaseDataService
    {
        Task<ClaseModel> GetByIdAsync(int id);
        Task<IEnumerable<ClaseModel>> GetAllAsync();
        Task<PagedResult<ClaseModel>> GetPagedAsync(ClaseFiltroModel filtro, int pageNumber, int pageSize);
        Task<ClaseModel> AddAsync(ClaseModel model);
        Task UpdateAsync(ClaseModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<ClaseModel> GetByNombreAsync(string nombre);
    }
}