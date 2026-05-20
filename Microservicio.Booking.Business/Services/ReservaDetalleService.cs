using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.ReservaDetalle;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class ReservaDetalleService : IReservaDetalleService
    {
        private readonly BookingDbContext _context;

        public ReservaDetalleService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ReservaDetalleResponse> GetByIdAsync(int id)
        {
            var entity = await _context.ReservaDetalles.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("ReservaDetalle con ID {id} no encontrado");
                
            return ReservaDetalleBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<ReservaDetalleResponse>> GetAllAsync()
        {
            var entities = await _context.ReservaDetalles.ToListAsync();
            return entities.Select(ReservaDetalleBusinessMapper.ToResponse);
        }

        public async Task<ReservaDetalleResponse> CreateAsync(CrearReservaDetalleRequest request)
        {
            // 1. Validar Stock del Vuelo (Marketplace)
            var vuelo = await _context.Vuelos
                .Include(v => v.Avion)
                .FirstOrDefaultAsync(v => v.Id == request.VueloId);

            if (vuelo == null)
                throw new BusinessException("Vuelo no encontrado.");

            var asientosOcupados = await _context.ReservaDetalles
                .CountAsync(r => r.VueloId == request.VueloId);

            if (asientosOcupados >= vuelo.Avion.CapacidadTotal)
                throw new BusinessException($"No hay stock disponible. La capacidad máxima es {vuelo.Avion.CapacidadTotal} y ya están reservados todos los asientos.");

            var entity = ReservaDetalleBusinessMapper.ToEntity(request);
            
            _context.ReservaDetalles.Add(entity);
            await _context.SaveChangesAsync();

            return ReservaDetalleBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarReservaDetalleRequest request)
        {
            var entity = await _context.ReservaDetalles.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("ReservaDetalle con ID {request.Id} no encontrado");

            entity.ReservaId = request.ReservaId;
            entity.VueloId = request.VueloId;
            entity.ClaseId = request.ClaseId;
            entity.TarifaId = request.TarifaId;
            entity.PrecioPagado = request.PrecioPagado;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.ReservaDetalles.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("ReservaDetalle con ID {id} no encontrado");

            _context.ReservaDetalles.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
