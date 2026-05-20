using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Aerolinea;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class AerolineaService : IAerolineaService
    {
        private readonly BookingDbContext _context;

        public AerolineaService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<AerolineaResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Aerolineas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Aerolínea con ID {id} no encontrada");
                
            return AerolineaBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<AerolineaResponse>> GetAllAsync()
        {
            var entities = await _context.Aerolineas.ToListAsync();
            return entities.Select(AerolineaBusinessMapper.ToResponse);
        }

        public async Task<AerolineaResponse> CreateAsync(CrearAerolineaRequest request)
        {
            var entity = AerolineaBusinessMapper.ToEntity(request);
            
            _context.Aerolineas.Add(entity);
            await _context.SaveChangesAsync();

            return AerolineaBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarAerolineaRequest request)
        {
            var entity = await _context.Aerolineas.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException($"Aerolínea con ID {request.Id} no encontrada");

            entity.Nombre = request.Nombre;
            entity.CodigoIata = request.CodigoIata;
            entity.Pais = request.Pais;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Aerolineas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Aerolínea con ID {id} no encontrada");

            _context.Aerolineas.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
