using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class ClaseRepository : Repository<ClaseEntity>, IClaseRepository
    {
        public ClaseRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<ClaseEntity> GetByNombreAsync(string nombre)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Nombre == nombre);
        }
    }
}