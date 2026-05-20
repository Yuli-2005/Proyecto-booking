using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface ITarifaRepository : IRepository<TarifaEntity>
    {
        Task<TarifaEntity> GetByNombreAsync(string nombre);
    }
}