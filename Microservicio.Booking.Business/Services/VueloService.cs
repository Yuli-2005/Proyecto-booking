using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Vuelo;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class VueloService : IVueloService
    {
        private readonly BookingDbContext _context;

        public VueloService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<VueloResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Vuelos.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Vuelo con ID {id} no encontrado");
                
            return VueloBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<VueloResponse>> GetAllAsync()
        {
            var entities = await _context.Vuelos.ToListAsync();
            return entities.Select(VueloBusinessMapper.ToResponse);
        }

        public async Task<VueloResponse> CreateAsync(CrearVueloRequest request)
        {
            // 1. Validar fechas
            if (request.FechaLlegada <= request.FechaSalida)
                throw new BusinessException("La fecha de llegada debe ser posterior a la de salida.");

            // 2. Validar duplicados
            var existe = await _context.Vuelos.AnyAsync(v => v.NumeroVuelo == request.NumeroVuelo);
            if (existe)
                throw new BusinessException($"Ya existe un vuelo con el número {request.NumeroVuelo}.");

            var entity = VueloBusinessMapper.ToEntity(request);
            
            _context.Vuelos.Add(entity);
            await _context.SaveChangesAsync();

            return VueloBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarVueloRequest request)
        {
            // 1. Validar fechas
            if (request.FechaLlegada <= request.FechaSalida)
                throw new BusinessException("La fecha de llegada debe ser posterior a la de salida.");

            var entity = await _context.Vuelos.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException($"Vuelo con ID {request.Id} no encontrado");

            entity.NumeroVuelo = request.NumeroVuelo;
            entity.AerolineaId = request.AerolineaId;
            entity.OrigenId = request.OrigenId;
            entity.DestinoId = request.DestinoId;
            entity.FechaSalida = request.FechaSalida;
            entity.FechaLlegada = request.FechaLlegada;
            entity.Duracion = request.Duracion;
            entity.AvionId = request.AvionId;
            entity.Estado = request.Estado;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Vuelos.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Vuelo con ID {id} no encontrado");

            _context.Vuelos.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCapacidadDisponibleAsync(int vueloId)
        {
            var vuelo = await _context.Vuelos
                .Include(v => v.Avion)
                .FirstOrDefaultAsync(v => v.Id == vueloId);

            if (vuelo == null) return 0;

            var asientosOcupados = await _context.ReservaDetalles
                .CountAsync(r => r.VueloId == vueloId);

            var disponible = vuelo.Avion.CapacidadTotal - asientosOcupados;
            return disponible > 0 ? disponible : 0;
        }
    }
}
