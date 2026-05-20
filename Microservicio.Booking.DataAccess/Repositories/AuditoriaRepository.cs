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
    public class AuditoriaRepository : Repository<AuditoriaEntity>, IAuditoriaRepository
    {
        public AuditoriaRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AuditoriaEntity>> GetByUsuarioIdAsync(int usuarioId)
        {
            return await _dbSet.Where(a => a.UsuarioId == usuarioId)
                .OrderByDescending(a => a.FechaHora)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditoriaEntity>> GetByTablaAsync(string tablaAfectada)
        {
            return await _dbSet.Where(a => a.TablaAfectada == tablaAfectada)
                .OrderByDescending(a => a.FechaHora)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditoriaEntity>> GetByFechaRangeAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _dbSet.Where(a => a.FechaHora >= fechaInicio && a.FechaHora <= fechaFin)
                .OrderByDescending(a => a.FechaHora)
                .ToListAsync();
        }

        public async Task RegistrarAccionAsync(int? usuarioId, string accion, string tablaAfectada, int? registroId, string datosAnteriores, string datosNuevos, string ipAddress)
        {
            var auditoria = new AuditoriaEntity
            {
                UsuarioId = usuarioId,
                Accion = accion,
                TablaAfectada = tablaAfectada,
                RegistroId = registroId,
                DatosAnteriores = datosAnteriores,
                DatosNuevos = datosNuevos,
                IpAddress = ipAddress,
                FechaHora = DateTime.Now
            };

            await _dbSet.AddAsync(auditoria);
            await _context.SaveChangesAsync();
        }
    }
}