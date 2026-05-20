using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IAeropuertoRepository : IRepository<AeropuertoEntity>
    {
        Task<AeropuertoEntity> GetByCodigoIataAsync(string codigoIata);
        Task<IEnumerable<AeropuertoEntity>> GetByCiudadAsync(string ciudad);
        Task<IEnumerable<AeropuertoEntity>> GetByPaisAsync(string pais);
    }
}