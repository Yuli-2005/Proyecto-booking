using System.Collections.Generic;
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
    public class ReservaDetalleDataService : IReservaDetalleDataService
    {
        private readonly BookingDbContext _context;
        private readonly ReservaDetalleDataMapper _mapper;

        public ReservaDetalleDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new ReservaDetalleDataMapper();
        }

        public async Task<ReservaDetalleModel> GetByIdAsync(int id)
        {
            var entity = await _context.ReservaDetalles
                .Include(rd => rd.Vuelo)
                .Include(rd => rd.Clase)
                .Include(rd => rd.Tarifa)
                .FirstOrDefaultAsync(rd => rd.Id == id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<ReservaDetalleModel>> GetAllAsync()
        {
            var entities = await _context.ReservaDetalles
                .Include(rd => rd.Vuelo)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<ReservaDetalleModel>> GetPagedAsync(ReservaDetalleFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.ReservaDetalles
                .Include(rd => rd.Vuelo)
                .AsQueryable();

            if (filtro != null)
            {
                if (filtro.ReservaId.HasValue)
                    query = query.Where(rd => rd.ReservaId == filtro.ReservaId.Value);
                if (filtro.VueloId.HasValue)
                    query = query.Where(rd => rd.VueloId == filtro.VueloId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<ReservaDetalleModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ReservaDetalleModel> AddAsync(ReservaDetalleModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.ReservaDetalles.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(ReservaDetalleModel model)
        {
            var entity = await _context.ReservaDetalles.FindAsync(model.Id);
            if (entity != null)
            {
                entity.PrecioPagado = model.PrecioPagado;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.ReservaDetalles.FindAsync(id);
            if (entity != null)
            {
                _context.ReservaDetalles.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ReservaDetalles.AnyAsync(rd => rd.Id == id);
        }

        public async Task<IEnumerable<ReservaDetalleModel>> GetByReservaIdAsync(int reservaId)
        {
            var entities = await _context.ReservaDetalles
                .Include(rd => rd.Vuelo)
                .Include(rd => rd.Clase)
                .Include(rd => rd.Tarifa)
                .Where(rd => rd.ReservaId == reservaId)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<IEnumerable<ReservaDetalleModel>> GetByVueloIdAsync(int vueloId)
        {
            var entities = await _context.ReservaDetalles
                .Include(rd => rd.Reserva)
                .Where(rd => rd.VueloId == vueloId)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }
    }
}