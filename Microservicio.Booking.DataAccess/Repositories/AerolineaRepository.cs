using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class AerolineaRepository : Repository<AerolineaEntity>, IAerolineaRepository
    {
        public AerolineaRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<AerolineaEntity> GetByCodigoIataAsync(string codigoIata)
        {
            return await _dbSet.FirstOrDefaultAsync(a => a.CodigoIata == codigoIata);
        }

        public async Task<IEnumerable<AerolineaEntity>> GetByPaisAsync(string pais)
        {
            return await _dbSet.Where(a => a.Pais == pais).ToListAsync();
        }
    }
}