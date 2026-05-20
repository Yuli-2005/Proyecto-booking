using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Avion;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class AvionService : IAvionService
    {
        private readonly BookingDbContext _context;

        public AvionService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<AvionResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Aviones.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Avión con ID {id} no encontrado");
                
            return AvionBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<AvionResponse>> GetAllAsync()
        {
            var entities = await _context.Aviones.ToListAsync();
            return entities.Select(AvionBusinessMapper.ToResponse);
        }

        public async Task<AvionResponse> CreateAsync(CrearAvionRequest request)
        {
            var entity = AvionBusinessMapper.ToEntity(request);
            
            _context.Aviones.Add(entity);
            await _context.SaveChangesAsync();

            return AvionBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarAvionRequest request)
        {
            var entity = await _context.Aviones.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException($"Avión con ID {request.Id} no encontrado");

            entity.Matricula = request.Matricula;
            entity.Modelo = request.Modelo;
            entity.CapacidadTotal = request.CapacidadTotal;
            entity.AerolineaId = request.AerolineaId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Aviones.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Avión con ID {id} no encontrado");

            _context.Aviones.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
