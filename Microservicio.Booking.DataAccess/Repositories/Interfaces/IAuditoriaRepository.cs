using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Repositories.Interfaces;

namespace Microservicio.Booking.DataAccess.Repositories.Interfaces
{
    public interface IAuditoriaRepository : IRepository<AuditoriaEntity>
    {
        Task<IEnumerable<AuditoriaEntity>> GetByUsuarioIdAsync(int usuarioId);
        Task<IEnumerable<AuditoriaEntity>> GetByTablaAsync(string tablaAfectada);
        Task<IEnumerable<AuditoriaEntity>> GetByFechaRangeAsync(DateTime fechaInicio, DateTime fechaFin);
        Task RegistrarAccionAsync(int? usuarioId, string accion, string tablaAfectada, int? registroId, string datosAnteriores, string datosNuevos, string ipAddress);
    }
}