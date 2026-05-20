using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IVueloRepository : IRepository<VueloEntity>
    {
        Task<IEnumerable<VueloEntity>> BuscarVuelosAsync(string origen, string destino, DateTime fechaSalida);
        Task<IEnumerable<VueloEntity>> GetByAerolineaIdAsync(int aerolineaId);
        Task<IEnumerable<VueloEntity>> GetByEstadoAsync(string estado);
        Task<bool> HasAsientosDisponiblesAsync(int vueloId, int cantidad);
    }
}