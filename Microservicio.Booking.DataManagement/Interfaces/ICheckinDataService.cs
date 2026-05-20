using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface ICheckinDataService
    {
        Task<CheckinModel> GetByIdAsync(int id);
        Task<IEnumerable<CheckinModel>> GetAllAsync();
        Task<PagedResult<CheckinModel>> GetPagedAsync(CheckinFiltroModel filtro, int pageNumber, int pageSize);
        Task<CheckinModel> AddAsync(CheckinModel model);
        Task UpdateAsync(CheckinModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<CheckinModel> GetByReservaDetalleAndPasajeroAsync(int reservaDetalleId, int pasajeroId);
        Task<IEnumerable<CheckinModel>> GetByReservaDetalleIdAsync(int reservaDetalleId);
        Task<IEnumerable<CheckinModel>> GetByPasajeroIdAsync(int pasajeroId);
        Task<bool> HasCheckinAsync(int reservaDetalleId, int pasajeroId);
        Task<CheckinModel> RealizarCheckinAsync(int reservaDetalleId, int pasajeroId, string metodo);
    }
}