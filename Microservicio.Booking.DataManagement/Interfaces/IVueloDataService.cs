using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IVueloDataService
    {
        Task<VueloModel> GetByIdAsync(int id);
        Task<IEnumerable<VueloModel>> GetAllAsync();
        Task<PagedResult<VueloModel>> GetPagedAsync(VueloFiltroModel filtro, int pageNumber, int pageSize);
        Task<VueloModel> AddAsync(VueloModel model);
        Task UpdateAsync(VueloModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<VueloModel>> BuscarVuelosAsync(string origen, string destino, DateTime fechaSalida);
        Task<IEnumerable<VueloModel>> GetByAerolineaIdAsync(int aerolineaId);
        Task<IEnumerable<VueloModel>> GetByEstadoAsync(string estado);
        Task<bool> HasAsientosDisponiblesAsync(int vueloId, int cantidad);
    }
}