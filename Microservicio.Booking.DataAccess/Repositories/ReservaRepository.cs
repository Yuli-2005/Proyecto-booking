using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class ReservaRepository : Repository<ReservaEntity>, IReservaRepository
    {
        public ReservaRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<ReservaEntity> GetByCodigoReservaAsync(string codigoReserva)
        {
            return await _dbSet
                .Include(r => r.Usuario)
                .Include(r => r.ReservaDetalles)
                .ThenInclude(rd => rd.Vuelo)
                .FirstOrDefaultAsync(r => r.CodigoReserva == codigoReserva);
        }

        public async Task<IEnumerable<ReservaEntity>> GetByUsuarioIdAsync(int usuarioId)
        {
            return await _dbSet
                .Include(r => r.ReservaDetalles)
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReservaEntity>> GetByEstadoAsync(string estado)
        {
            return await _dbSet
                .Include(r => r.Usuario)
                .Where(r => r.Estado == estado)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalGastadoByUsuarioIdAsync(int usuarioId)
        {
            return await _dbSet
                .Where(r => r.UsuarioId == usuarioId && r.Estado == "confirmada")
                .SumAsync(r => r.TotalPrecio);
        }
    }
}