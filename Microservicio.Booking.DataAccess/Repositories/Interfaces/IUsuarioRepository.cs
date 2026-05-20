using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IUsuarioRepository : IRepository<UsuarioEntity>
    {
        Task<UsuarioEntity> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task UpdateUltimoAccesoAsync(int usuarioId);
        Task<IEnumerable<UsuarioEntity>> GetByRolAsync(string rol);
    }
}