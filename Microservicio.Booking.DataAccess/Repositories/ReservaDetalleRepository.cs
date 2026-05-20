using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class ReservaDetalleRepository : Repository<ReservaDetalleEntity>, IReservaDetalleRepository
    {
        public ReservaDetalleRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ReservaDetalleEntity>> GetByReservaIdAsync(int reservaId)
        {
            return await _dbSet
                .Include(rd => rd.Vuelo)
                    .ThenInclude(v => v.Aerolinea)
                .Include(rd => rd.Vuelo)
                    .ThenInclude(v => v.Origen)
                .Include(rd => rd.Vuelo)
                    .ThenInclude(v => v.Destino)
                .Include(rd => rd.Clase)
                .Include(rd => rd.Tarifa)
                .Where(rd => rd.ReservaId == reservaId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReservaDetalleEntity>> GetByVueloIdAsync(int vueloId)
        {
            return await _dbSet
                .Include(rd => rd.Reserva)
                .Where(rd => rd.VueloId == vueloId)
                .ToListAsync();
        }
    }
}