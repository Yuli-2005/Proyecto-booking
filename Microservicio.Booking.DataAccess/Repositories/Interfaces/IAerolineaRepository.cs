using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IAerolineaRepository : IRepository<AerolineaEntity>
    {
        Task<AerolineaEntity> GetByCodigoIataAsync(string codigoIata);
        Task<IEnumerable<AerolineaEntity>> GetByPaisAsync(string pais);
    }
}