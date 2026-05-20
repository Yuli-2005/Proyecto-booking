using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Interfaces;
using Microservicio.Booking.DataManagement.Models;
using Microservicio.Booking.DataManagement.Mappers;
using Microservicio.Booking.DataAccess.Common;


namespace Microservicio.Booking.DataManagement.Services
{
    public class FacturaDataService : IFacturaDataService
    {
        private readonly BookingDbContext _context;
        private readonly FacturaDataMapper _mapper;

        public FacturaDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new FacturaDataMapper();
        }

        public async Task<FacturaModel> GetByIdAsync(int id)
        {
            var entity = await _context.Facturas.FindAsync(id);
            return _mapper.ToModel(entity);
        }

        public async Task<PagedResult<FacturaModel>> GetPagedAsync(FacturaFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Facturas.AsQueryable();

            if (filtro != null)
            {
                if (filtro.ReservaId.HasValue)
                    query = query.Where(f => f.ReservaId == filtro.ReservaId.Value);
                if (!string.IsNullOrEmpty(filtro.NumeroFactura))
                    query = query.Where(f => f.NumeroFactura.Contains(filtro.NumeroFactura));
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<FacturaModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<FacturaModel> AddAsync(FacturaModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Facturas.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(FacturaModel model)
        {
            var entity = await _context.Facturas.FindAsync(model.Id);
            if (entity != null)
            {
                entity.PdfUrl = model.PdfUrl;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Facturas.FindAsync(id);
            if (entity != null)
            {
                _context.Facturas.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Facturas.AnyAsync(f => f.Id == id);
        }

        public async Task<FacturaModel> GetByReservaIdAsync(int reservaId)
        {
            var entity = await _context.Facturas.FirstOrDefaultAsync(f => f.ReservaId == reservaId);
            return _mapper.ToModel(entity);
        }

        public async Task<FacturaModel> GetByNumeroFacturaAsync(string numeroFactura)
        {
            var entity = await _context.Facturas.FirstOrDefaultAsync(f => f.NumeroFactura == numeroFactura);
            return _mapper.ToModel(entity);
        }

        public async Task<bool> NumeroFacturaExistsAsync(string numeroFactura)
        {
            return await _context.Facturas.AnyAsync(f => f.NumeroFactura == numeroFactura);
        }

        public async Task<FacturaModel> GenerarFacturaAsync(int reservaId)
        {
            var reserva = await _context.Reservas.FindAsync(reservaId);
            if (reserva == null) return null;

            var factura = new FacturaEntity
            {
                ReservaId = reservaId,
                NumeroFactura = $"FAC-{DateTime.Now:yyyyMMdd}-{reservaId}",
                Monto = reserva.TotalPrecio,
                FechaEmision = DateTime.Now,
                PdfUrl = null
            };

            await _context.Facturas.AddAsync(factura);
            await _context.SaveChangesAsync();

            return _mapper.ToModel(factura);
        }
    }
}