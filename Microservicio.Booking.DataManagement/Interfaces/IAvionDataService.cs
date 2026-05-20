using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IAvionDataService
    {
        Task<AvionModel> GetByIdAsync(int id);
        Task<IEnumerable<AvionModel>> GetAllAsync();
        Task<PagedResult<AvionModel>> GetPagedAsync(AvionFiltroModel filtro, int pageNumber, int pageSize);
        Task<AvionModel> AddAsync(AvionModel model);
        Task UpdateAsync(AvionModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<AvionModel> GetByMatriculaAsync(string matricula);
        Task<IEnumerable<AvionModel>> GetByAerolineaIdAsync(int aerolineaId);
        Task<IEnumerable<AvionModel>> GetByModeloAsync(string modelo);
    }
}