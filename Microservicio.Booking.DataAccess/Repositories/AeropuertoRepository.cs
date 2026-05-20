using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class AeropuertoRepository : Repository<AeropuertoEntity>, IAeropuertoRepository
    {
        public AeropuertoRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<AeropuertoEntity> GetByCodigoIataAsync(string codigoIata)
        {
            return await _dbSet.FirstOrDefaultAsync(a => a.CodigoIata == codigoIata);
        }

        public async Task<IEnumerable<AeropuertoEntity>> GetByCiudadAsync(string ciudad)
        {
            return await _dbSet.Where(a => a.Ciudad == ciudad).ToListAsync();
        }

        public async Task<IEnumerable<AeropuertoEntity>> GetByPaisAsync(string pais)
        {
            return await _dbSet.Where(a => a.Pais == pais).ToListAsync();
        }
    }
}