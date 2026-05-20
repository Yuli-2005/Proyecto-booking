using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Queries
{
    public class ReservaQueryRepository
    {
        private readonly BookingDbContext _context;

        public ReservaQueryRepository(BookingDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene reserva completa por código (con todos los detalles)
        /// </summary>
        public async Task<ReservaEntity> GetReservaCompletaByCodigoAsync(string codigoReserva)
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Vuelo)
                        .ThenInclude(v => v.Aerolinea)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Vuelo)
                        .ThenInclude(v => v.Origen)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Vuelo)
                        .ThenInclude(v => v.Destino)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Clase)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Tarifa)
                .Include(r => r.Pasajeros)
                .Include(r => r.Factura)
                .FirstOrDefaultAsync(r => r.CodigoReserva == codigoReserva);
        }

        /// <summary>
        /// Obtiene reservas por estado con información de usuario
        /// </summary>
        public async Task<IEnumerable<ReservaEntity>> GetReservasByEstadoWithUsuarioAsync(string estado)
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.ReservaDetalles)
                .Where(r => r.Estado == estado)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene reservas recientes (últimos N días)
        /// </summary>
        public async Task<IEnumerable<ReservaEntity>> GetReservasRecientesAsync(int dias)
        {
            var fechaLimite = DateTime.Now.AddDays(-dias);
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Vuelo)
                .Where(r => r.FechaReserva >= fechaLimite)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene estadísticas de reservas por mes
        /// </summary>
        public async Task<Dictionary<string, decimal>> GetEstadisticasReservasPorMesAsync(int año)
        {
            var estadisticas = await _context.Reservas
                .Where(r => r.FechaReserva.Year == año && r.Estado == "confirmada")
                .GroupBy(r => r.FechaReserva.Month)
                .Select(g => new { Mes = g.Key, Total = g.Sum(r => r.TotalPrecio) })
                .OrderBy(x => x.Mes)
                .ToListAsync();

            var resultado = new Dictionary<string, decimal>();
            foreach (var item in estadisticas)
            {
                string nombreMes = new DateTime(año, item.Mes, 1).ToString("MMMM");
                resultado[nombreMes] = item.Total;
            }

            return resultado;
        }

        /// <summary>
        /// Obtiene reservas que requieren facturación pendiente
        /// </summary>
        public async Task<IEnumerable<ReservaEntity>> GetReservasSinFacturaAsync()
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Where(r => r.Estado == "confirmada" && !_context.Facturas.Any(f => f.ReservaId == r.Id))
                .OrderBy(r => r.FechaReserva)
                .ToListAsync();
        }
    }
}