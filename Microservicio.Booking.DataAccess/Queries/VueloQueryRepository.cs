using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Queries
{
    public class VueloQueryRepository
    {
        private readonly BookingDbContext _context;

        public VueloQueryRepository(BookingDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Busca vuelos por origen, destino y fecha (con todos los detalles)
        /// </summary>
        public async Task<IEnumerable<VueloEntity>> BuscarVuelosDisponiblesAsync(string origen, string destino, DateTime fechaSalida)
        {
            return await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .Include(v => v.Avion)
                .Where(v => v.Origen.CodigoIata == origen
                    && v.Destino.CodigoIata == destino
                    && v.FechaSalida.Date == fechaSalida.Date
                    && v.Estado == "programado")
                .OrderBy(v => v.FechaSalida)
                .ThenBy(v => v.NumeroVuelo)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene vuelos con más reservas (los más populares)
        /// </summary>
        public async Task<IEnumerable<VueloEntity>> GetVuelosMasPopularesAsync(int top)
        {
            var query = from v in _context.Vuelos
                        join rd in _context.ReservaDetalles on v.Id equals rd.VueloId
                        group rd by new { v.Id, v.NumeroVuelo, v.AerolineaId, v.OrigenId, v.DestinoId } into g
                        orderby g.Count() descending
                        select new VueloEntity
                        {
                            Id = g.Key.Id,
                            NumeroVuelo = g.Key.NumeroVuelo,
                            AerolineaId = g.Key.AerolineaId,
                            OrigenId = g.Key.OrigenId,
                            DestinoId = g.Key.DestinoId,
                            ReservaDetalles = g.ToList()
                        };

            var resultados = await query.Take(top).ToListAsync();

            // Cargar navegación adicional
            foreach (var vuelo in resultados)
            {
                vuelo.Aerolinea = await _context.Aerolineas.FindAsync(vuelo.AerolineaId);
                vuelo.Origen = await _context.Aeropuertos.FindAsync(vuelo.OrigenId);
                vuelo.Destino = await _context.Aeropuertos.FindAsync(vuelo.DestinoId);
            }

            return resultados;
        }

        /// <summary>
        /// Obtiene vuelos por rango de fechas
        /// </summary>
        public async Task<IEnumerable<VueloEntity>> GetVuelosByFechaRangeAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .Where(v => v.FechaSalida >= fechaInicio && v.FechaSalida <= fechaFin)
                .OrderBy(v => v.FechaSalida)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene vuelos cancelados o demorados
        /// </summary>
        public async Task<IEnumerable<VueloEntity>> GetVuelosConProblemasAsync()
        {
            return await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .Where(v => v.Estado == "cancelado" || v.Estado == "demorado")
                .OrderByDescending(v => v.FechaSalida)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene resumen de ocupación de vuelos por fecha
        /// </summary>
        public async Task<Dictionary<int, int>> GetOcupacionVuelosAsync()
        {
            var ocupacion = from rd in _context.ReservaDetalles
                            group rd by rd.VueloId into g
                            select new { VueloId = g.Key, Pasajeros = g.Count() };

            return await ocupacion.ToDictionaryAsync(x => x.VueloId, x => x.Pasajeros);
        }
    }
}