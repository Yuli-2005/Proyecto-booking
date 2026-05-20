using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Factura;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly BookingDbContext _context;

        public FacturaService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<FacturaResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Facturas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Factura con ID {id} no encontrado");
                
            return FacturaBusinessMapper.ToResponse(entity);
        }

        public async Task<FacturaResponse> GetByReservaIdAsync(int reservaId)
        {
            var entity = await _context.Facturas
                .FirstOrDefaultAsync(f => f.ReservaId == reservaId);
                
            return FacturaBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<FacturaResponse>> GetAllAsync()
        {
            var entities = await _context.Facturas.ToListAsync();
            return entities.Select(FacturaBusinessMapper.ToResponse);
        }

        public async Task<FacturaResponse> CreateAsync(CrearFacturaRequest request)
        {
            // Evitar duplicados (HU-Factura)
            var existing = await _context.Facturas.FirstOrDefaultAsync(f => f.ReservaId == request.ReservaId);
            if (existing != null) return FacturaBusinessMapper.ToResponse(existing);

            var entity = FacturaBusinessMapper.ToEntity(request);
            
            _context.Facturas.Add(entity);
            await _context.SaveChangesAsync();

            return FacturaBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarFacturaRequest request)
        {
            var entity = await _context.Facturas.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException($"Factura con ID {request.Id} no encontrado");

            entity.ReservaId = request.ReservaId;
            entity.NumeroFactura = request.NumeroFactura;
            entity.Monto = request.Monto;
            entity.FechaEmision = request.FechaEmision;
            entity.PdfUrl = request.PdfUrl;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Facturas.FindAsync(id);
            if (entity == null)
                throw new NotFoundException("Factura con ID {id} no encontrado");

            _context.Facturas.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
