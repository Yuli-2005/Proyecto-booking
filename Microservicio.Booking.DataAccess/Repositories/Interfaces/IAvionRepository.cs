using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IAvionRepository : IRepository<AvionEntity>
    {
        Task<AvionEntity> GetByMatriculaAsync(string matricula);
        Task<IEnumerable<AvionEntity>> GetByAerolineaIdAsync(int aerolineaId);
        Task<IEnumerable<AvionEntity>> GetByModeloAsync(string modelo);
    }
}