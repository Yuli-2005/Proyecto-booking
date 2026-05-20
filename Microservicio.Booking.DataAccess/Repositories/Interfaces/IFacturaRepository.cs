using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IFacturaRepository : IRepository<FacturaEntity>
    {
        Task<FacturaEntity> GetByReservaIdAsync(int reservaId);
        Task<FacturaEntity> GetByNumeroFacturaAsync(string numeroFactura);
        Task<bool> NumeroFacturaExistsAsync(string numeroFactura);
    }
}