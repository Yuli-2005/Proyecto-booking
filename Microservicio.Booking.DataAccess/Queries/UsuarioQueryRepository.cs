using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Queries
{
    public class UsuarioQueryRepository
    {
        private readonly BookingDbContext _context;

        public UsuarioQueryRepository(BookingDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene usuarios activos con sus reservas
        /// </summary>
        public async Task<IEnumerable<UsuarioEntity>> GetUsuariosActivosConReservasAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Reservas)
                .Where(u => u.Activo == true)
                .OrderBy(u => u.Nombre)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene usuario por email con todas sus reservas y detalles
        /// </summary>
        public async Task<UsuarioEntity> GetUsuarioCompletoByEmailAsync(string email)
        {
            return await _context.Usuarios
                .Include(u => u.Reservas)
                    .ThenInclude(r => r.ReservaDetalles)
                        .ThenInclude(rd => rd.Vuelo)
                            .ThenInclude(v => v.Aerolinea)
                .Include(u => u.Reservas)
                    .ThenInclude(r => r.ReservaDetalles)
                        .ThenInclude(rd => rd.Clase)
                .Include(u => u.Reservas)
                    .ThenInclude(r => r.ReservaDetalles)
                        .ThenInclude(rd => rd.Tarifa)
                .Include(u => u.Reservas)
                    .ThenInclude(r => r.Pasajeros)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        /// <summary>
        /// Obtiene usuarios que han gastado más de un monto específico
        /// </summary>
        public async Task<IEnumerable<UsuarioEntity>> GetUsuariosByGastoMinimoAsync(decimal montoMinimo)
        {
            var query = from u in _context.Usuarios
                        join r in _context.Reservas on u.Id equals r.UsuarioId
                        where r.Estado == "confirmada"
                        group r by new { u.Id, u.Nombre, u.Email } into g
                        where g.Sum(r => r.TotalPrecio) > montoMinimo
                        select new UsuarioEntity
                        {
                            Id = g.Key.Id,
                            Nombre = g.Key.Nombre,
                            Email = g.Key.Email,
                            Reservas = g.ToList()
                        };

            return await query.ToListAsync();
        }

        /// <summary>
        /// Obtiene estadísticas de usuarios por rol
        /// </summary>
        public async Task<Dictionary<string, int>> GetEstadisticasUsuariosPorRolAsync()
        {
            return await _context.Usuarios
                .GroupBy(u => u.Rol)
                .Select(g => new { Rol = g.Key, Cantidad = g.Count() })
                .ToDictionaryAsync(x => x.Rol, x => x.Cantidad);
        }
    }
}