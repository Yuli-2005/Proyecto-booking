using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IReservaRepository : IRepository<ReservaEntity>
    {
        Task<ReservaEntity> GetByCodigoReservaAsync(string codigoReserva);
        Task<IEnumerable<ReservaEntity>> GetByUsuarioIdAsync(int usuarioId);
        Task<IEnumerable<ReservaEntity>> GetByEstadoAsync(string estado);
        Task<decimal> GetTotalGastadoByUsuarioIdAsync(int usuarioId);
    }
}