using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class CheckinRepository : Repository<CheckinEntity>, ICheckinRepository
    {
        public CheckinRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<CheckinEntity> GetByReservaDetalleAndPasajeroAsync(int reservaDetalleId, int pasajeroId)
        {
            return await _dbSet
                .Include(c => c.ReservaDetalle)
                    .ThenInclude(rd => rd.Vuelo)
                .Include(c => c.Pasajero)
                .FirstOrDefaultAsync(c => c.ReservaDetalleId == reservaDetalleId && c.PasajeroId == pasajeroId);
        }

        public async Task<IEnumerable<CheckinEntity>> GetByReservaDetalleIdAsync(int reservaDetalleId)
        {
            return await _dbSet
                .Include(c => c.Pasajero)
                .Where(c => c.ReservaDetalleId == reservaDetalleId)
                .ToListAsync();
        }

        public async Task<IEnumerable<CheckinEntity>> GetByPasajeroIdAsync(int pasajeroId)
        {
            return await _dbSet
                .Include(c => c.ReservaDetalle)
                    .ThenInclude(rd => rd.Vuelo)
                .Where(c => c.PasajeroId == pasajeroId)
                .ToListAsync();
        }

        public async Task<bool> HasCheckinAsync(int reservaDetalleId, int pasajeroId)
        {
            return await _dbSet.AnyAsync(c => c.ReservaDetalleId == reservaDetalleId && c.PasajeroId == pasajeroId);
        }
    }
}