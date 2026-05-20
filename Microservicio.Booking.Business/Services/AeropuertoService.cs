using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Aeropuerto;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class AeropuertoService : IAeropuertoService
    {
        private readonly BookingDbContext _context;

        public AeropuertoService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<AeropuertoResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Aeropuertos.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Aeropuerto con ID {id} no encontrado");
                
            return AeropuertoBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<AeropuertoResponse>> GetAllAsync()
        {
            var entities = await _context.Aeropuertos.ToListAsync();
            return entities.Select(AeropuertoBusinessMapper.ToResponse);
        }

        public async Task<AeropuertoResponse> CreateAsync(CrearAeropuertoRequest request)
        {
            var entity = AeropuertoBusinessMapper.ToEntity(request);
            
            _context.Aeropuertos.Add(entity);
            await _context.SaveChangesAsync();

            return AeropuertoBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarAeropuertoRequest request)
        {
            var entity = await _context.Aeropuertos.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException($"Aeropuerto con ID {request.Id} no encontrado");

            entity.Nombre = request.Nombre;
            entity.CodigoIata = request.CodigoIata;
            entity.Ciudad = request.Ciudad;
            entity.Pais = request.Pais;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Aeropuertos.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Aeropuerto con ID {id} no encontrado");

            _context.Aeropuertos.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
