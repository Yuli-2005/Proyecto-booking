using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class PasajeroRepository : Repository<PasajeroEntity>, IPasajeroRepository
    {
        public PasajeroRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PasajeroEntity>> GetByReservaIdAsync(int reservaId)
        {
            return await _dbSet
                .Where(p => p.ReservaId == reservaId)
                .ToListAsync();
        }

        public async Task<PasajeroEntity> GetByDocumentoAsync(string numeroDocumento)
        {
            return await _dbSet
                .Include(p => p.Reserva)
                .FirstOrDefaultAsync(p => p.NumeroDocumento == numeroDocumento);
        }
    }
}