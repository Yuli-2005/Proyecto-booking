using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Tarifa;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class TarifaService : ITarifaService
    {
        private readonly BookingDbContext _context;

        public TarifaService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<TarifaResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Tarifas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Tarifa con ID {id} no encontrado");
                
            return TarifaBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<TarifaResponse>> GetAllAsync()
        {
            var entities = await _context.Tarifas.ToListAsync();
            return entities.Select(TarifaBusinessMapper.ToResponse);
        }

        public async Task<TarifaResponse> CreateAsync(CrearTarifaRequest request)
        {
            var entity = TarifaBusinessMapper.ToEntity(request);
            
            _context.Tarifas.Add(entity);
            await _context.SaveChangesAsync();

            return TarifaBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarTarifaRequest request)
        {
            var entity = await _context.Tarifas.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("Tarifa con ID {request.Id} no encontrado");

            entity.Nombre = request.Nombre;
            entity.PermiteCambio = request.PermiteCambio;
            entity.PorcentajeReembolso = request.PorcentajeReembolso;
            entity.EquipajeMano = request.EquipajeMano;
            entity.EquipajeBodegaKgs = request.EquipajeBodegaKgs;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Tarifas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Tarifa con ID {id} no encontrado");

            _context.Tarifas.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
