using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Pasajero;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class PasajeroService : IPasajeroService
    {
        private readonly BookingDbContext _context;

        public PasajeroService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<PasajeroResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Pasajeros.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Pasajero con ID {id} no encontrado");
                
            return PasajeroBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<PasajeroResponse>> GetAllAsync()
        {
            var entities = await _context.Pasajeros.ToListAsync();
            return entities.Select(PasajeroBusinessMapper.ToResponse);
        }

        public async Task<PasajeroResponse> CreateAsync(CrearPasajeroRequest request)
        {
            var entity = PasajeroBusinessMapper.ToEntity(request);
            
            _context.Pasajeros.Add(entity);
            await _context.SaveChangesAsync();

            return PasajeroBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarPasajeroRequest request)
        {
            var entity = await _context.Pasajeros.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("Pasajero con ID {request.Id} no encontrado");

            entity.ReservaId = request.ReservaId;
            entity.Nombre = request.Nombre;
            entity.Apellido = request.Apellido;
            entity.NumeroDocumento = request.NumeroDocumento;
            entity.FechaNacimiento = request.FechaNacimiento;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Pasajeros.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Pasajero con ID {id} no encontrado");

            _context.Pasajeros.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
