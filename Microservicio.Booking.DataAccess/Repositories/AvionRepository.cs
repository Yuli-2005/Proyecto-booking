using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class AvionRepository : Repository<AvionEntity>, IAvionRepository
    {
        public AvionRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<AvionEntity> GetByMatriculaAsync(string matricula)
        {
            return await _dbSet.FirstOrDefaultAsync(a => a.Matricula == matricula);
        }

        public async Task<IEnumerable<AvionEntity>> GetByAerolineaIdAsync(int aerolineaId)
        {
            return await _dbSet.Where(a => a.AerolineaId == aerolineaId).ToListAsync();
        }

        public async Task<IEnumerable<AvionEntity>> GetByModeloAsync(string modelo)
        {
            return await _dbSet.Where(a => a.Modelo == modelo).ToListAsync();
        }
    }
}