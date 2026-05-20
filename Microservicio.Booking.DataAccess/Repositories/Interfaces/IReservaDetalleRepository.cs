using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IReservaDetalleRepository : IRepository<ReservaDetalleEntity>
    {
        Task<IEnumerable<ReservaDetalleEntity>> GetByReservaIdAsync(int reservaId);
        Task<IEnumerable<ReservaDetalleEntity>> GetByVueloIdAsync(int vueloId);
    }
}