using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Checkin;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class CheckinService : ICheckinService
    {
        private readonly BookingDbContext _context;

        public CheckinService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<CheckinResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Checkins.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Checkin con ID {id} no encontrado");
                
            return CheckinBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<CheckinResponse>> GetAllAsync()
        {
            var entities = await _context.Checkins.ToListAsync();
            return entities.Select(CheckinBusinessMapper.ToResponse);
        }

        public async Task<CheckinResponse> CreateAsync(CrearCheckinRequest request)
        {
            var entity = CheckinBusinessMapper.ToEntity(request);
            
            _context.Checkins.Add(entity);
            await _context.SaveChangesAsync();

            return CheckinBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarCheckinRequest request)
        {
            var entity = await _context.Checkins.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("Checkin con ID {request.Id} no encontrado");

            entity.ReservaDetalleId = request.ReservaDetalleId;
            entity.PasajeroId = request.PasajeroId;
            entity.HoraCheckin = request.HoraCheckin;
            entity.Metodo = request.Metodo;
            entity.Estado = request.Estado;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Checkins.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Checkin con ID {id} no encontrado");

            _context.Checkins.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
