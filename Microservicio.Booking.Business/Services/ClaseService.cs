using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Clase;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class ClaseService : IClaseService
    {
        private readonly BookingDbContext _context;

        public ClaseService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ClaseResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Clases.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Clase con ID {id} no encontrado");
                
            return ClaseBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<ClaseResponse>> GetAllAsync()
        {
            var entities = await _context.Clases.ToListAsync();
            return entities.Select(ClaseBusinessMapper.ToResponse);
        }

        public async Task<ClaseResponse> CreateAsync(CrearClaseRequest request)
        {
            var entity = ClaseBusinessMapper.ToEntity(request);
            
            _context.Clases.Add(entity);
            await _context.SaveChangesAsync();

            return ClaseBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarClaseRequest request)
        {
            var entity = await _context.Clases.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("Clase con ID {request.Id} no encontrado");

            entity.Nombre = request.Nombre;
            entity.FactorPrecio = request.FactorPrecio;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Clases.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Clase con ID {id} no encontrado");

            _context.Clases.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
