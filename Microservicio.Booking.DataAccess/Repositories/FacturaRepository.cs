using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class FacturaRepository : Repository<FacturaEntity>, IFacturaRepository
    {
        public FacturaRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<FacturaEntity> GetByReservaIdAsync(int reservaId)
        {
            return await _dbSet
                .Include(f => f.Reserva)
                .FirstOrDefaultAsync(f => f.ReservaId == reservaId);
        }

        public async Task<FacturaEntity> GetByNumeroFacturaAsync(string numeroFactura)
        {
            return await _dbSet
                .Include(f => f.Reserva)
                .FirstOrDefaultAsync(f => f.NumeroFactura == numeroFactura);
        }

        public async Task<bool> NumeroFacturaExistsAsync(string numeroFactura)
        {
            return await _dbSet.AnyAsync(f => f.NumeroFactura == numeroFactura);
        }
    }
}