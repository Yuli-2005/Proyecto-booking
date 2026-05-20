using Microservicio.Booking.DataAccess.Common;
using Microservicio.Booking.DataManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Interfaces
{
    public interface IUsuarioDataService
    {
        Task<UsuarioModel> GetByIdAsync(int id);
        Task<IEnumerable<UsuarioModel>> GetAllAsync();
        Task<PagedResult<UsuarioModel>> GetPagedAsync(UsuarioFiltroModel filtro, int pageNumber, int pageSize);
        Task<UsuarioModel> AddAsync(UsuarioModel model);
        Task UpdateAsync(UsuarioModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<UsuarioModel> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<UsuarioModel> LoginAsync(string email, string password);
        Task UpdateUltimoAccesoAsync(int id);
        Task<IEnumerable<UsuarioModel>> GetByRolAsync(string rol);
    }
}