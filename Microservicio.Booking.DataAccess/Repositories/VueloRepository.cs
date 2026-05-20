using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories
{
    public class VueloRepository : Repository<VueloEntity>, IVueloRepository
    {
        public VueloRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<VueloEntity>> BuscarVuelosAsync(string origen, string destino, DateTime fechaSalida)
        {
            return await _dbSet
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .Include(v => v.Avion)
                .Where(v => v.Origen.CodigoIata == origen
                    && v.Destino.CodigoIata == destino
                    && v.FechaSalida.Date == fechaSalida.Date
                    && v.Estado == "programado")
                .OrderBy(v => v.FechaSalida)
                .ToListAsync();
        }

        public async Task<IEnumerable<VueloEntity>> GetByAerolineaIdAsync(int aerolineaId)
        {
            return await _dbSet
                .Include(v => v.Aerolinea)
                .Where(v => v.AerolineaId == aerolineaId)
                .ToListAsync();
        }

        public async Task<IEnumerable<VueloEntity>> GetByEstadoAsync(string estado)
        {
            return await _dbSet
                .Include(v => v.Aerolinea)
                .Where(v => v.Estado == estado)
                .ToListAsync();
        }

        public async Task<bool> HasAsientosDisponiblesAsync(int vueloId, int cantidad)
        {
            // Por ahora, siempre retorna true. Se puede ajustar según reglas de negocio
            var vuelo = await GetByIdAsync(vueloId);
            return vuelo != null;
        }
    }
}