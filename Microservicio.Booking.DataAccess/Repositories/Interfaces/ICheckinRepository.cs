using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface ICheckinRepository : IRepository<CheckinEntity>
    {
        Task<CheckinEntity> GetByReservaDetalleAndPasajeroAsync(int reservaDetalleId, int pasajeroId);
        Task<IEnumerable<CheckinEntity>> GetByReservaDetalleIdAsync(int reservaDetalleId);
        Task<IEnumerable<CheckinEntity>> GetByPasajeroIdAsync(int pasajeroId);
        Task<bool> HasCheckinAsync(int reservaDetalleId, int pasajeroId);
    }
}