using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class TarifaRepository : Repository<TarifaEntity>, ITarifaRepository
    {
        public TarifaRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<TarifaEntity> GetByNombreAsync(string nombre)
        {
            return await _dbSet.FirstOrDefaultAsync(t => t.Nombre == nombre);
        }
    }
}