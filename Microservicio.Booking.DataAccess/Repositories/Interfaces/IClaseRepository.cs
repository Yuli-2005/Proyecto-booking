using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IClaseRepository : IRepository<ClaseEntity>
    {
        Task<ClaseEntity> GetByNombreAsync(string nombre);
    }
}