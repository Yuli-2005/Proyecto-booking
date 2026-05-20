using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IPasajeroRepository : IRepository<PasajeroEntity>
    {
        Task<IEnumerable<PasajeroEntity>> GetByReservaIdAsync(int reservaId);
        Task<PasajeroEntity> GetByDocumentoAsync(string numeroDocumento);
    }
}