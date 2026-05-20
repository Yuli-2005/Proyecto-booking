using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Reserva;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class ReservaService : IReservaService
    {
        private readonly BookingDbContext _context;

        public ReservaService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ReservaResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Reservas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Reserva con ID {id} no encontrado");
                
            return ReservaBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<ReservaResponse>> GetAllAsync(int? usuarioId = null)
        {
            var query = _context.Reservas.AsQueryable();
            
            if (usuarioId.HasValue)
            {
                query = query.Where(r => r.UsuarioId == usuarioId.Value);
            }

            var entities = await query.ToListAsync();
            return entities.Select(ReservaBusinessMapper.ToResponse);
        }

        public async Task<ReservaResponse> CreateAsync(CrearReservaRequest request)
        {
            var entity = ReservaBusinessMapper.ToEntity(request);
            
            _context.Reservas.Add(entity);
            await _context.SaveChangesAsync();

            return ReservaBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarReservaRequest request)
        {
            var entity = await _context.Reservas.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("Reserva con ID {request.Id} no encontrado");

            if (!string.IsNullOrEmpty(request.CodigoReserva)) entity.CodigoReserva = request.CodigoReserva;
            if (request.UsuarioId.HasValue && request.UsuarioId > 0) entity.UsuarioId = request.UsuarioId.Value;
            if (request.FechaReserva.HasValue) entity.FechaReserva = request.FechaReserva.Value;
            if (!string.IsNullOrEmpty(request.Estado)) entity.Estado = request.Estado;
            if (request.TotalPrecio.HasValue && request.TotalPrecio > 0) entity.TotalPrecio = request.TotalPrecio.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Reservas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Reserva con ID {id} no encontrado");

            _context.Reservas.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
