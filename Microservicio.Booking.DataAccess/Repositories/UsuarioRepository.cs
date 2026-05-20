using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class UsuarioRepository : Repository<UsuarioEntity>, IUsuarioRepository
    {
        public UsuarioRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<UsuarioEntity> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task UpdateUltimoAccesoAsync(int usuarioId)
        {
            var usuario = await GetByIdAsync(usuarioId);
            if (usuario != null)
            {
                usuario.UltimoAcceso = DateTime.Now;
                await UpdateAsync(usuario);
            }
        }

        public async Task<IEnumerable<UsuarioEntity>> GetByRolAsync(string rol)
        {
            return await _dbSet.Where(u => u.Rol == rol).ToListAsync();
        }
    }
}