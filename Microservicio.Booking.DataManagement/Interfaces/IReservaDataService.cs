using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IReservaDataService
    {
        Task<ReservaModel> GetByIdAsync(int id);
        Task<IEnumerable<ReservaModel>> GetAllAsync();
        Task<PagedResult<ReservaModel>> GetPagedAsync(ReservaFiltroModel filtro, int pageNumber, int pageSize);
        Task<ReservaModel> AddAsync(ReservaModel model);
        Task UpdateAsync(ReservaModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<ReservaModel> GetByCodigoReservaAsync(string codigoReserva);
        Task<IEnumerable<ReservaModel>> GetByUsuarioIdAsync(int usuarioId);
        Task<IEnumerable<ReservaModel>> GetByEstadoAsync(string estado);
        Task<decimal> GetTotalGastadoByUsuarioIdAsync(int usuarioId);
        Task<ReservaModel> CrearReservaCompletaAsync(ReservaModel model);
        Task<ReservaModel> CancelarReservaAsync(int id, string motivo);
    }
}