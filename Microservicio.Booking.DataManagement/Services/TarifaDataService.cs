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
    public class TarifaDataService : ITarifaDataService
    {
        private readonly BookingDbContext _context;
        private readonly TarifaDataMapper _mapper;

        public TarifaDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new TarifaDataMapper();
        }

        public async Task<TarifaModel> GetByIdAsync(int id)
        {
            var entity = await _context.Tarifas.FindAsync(id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<TarifaModel>> GetAllAsync()
        {
            var entities = await _context.Tarifas.ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<TarifaModel>> GetPagedAsync(TarifaFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Tarifas.AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.Nombre))
                    query = query.Where(t => t.Nombre.Contains(filtro.Nombre));
                if (filtro.PermiteCambio.HasValue)
                    query = query.Where(t => t.PermiteCambio == filtro.PermiteCambio.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<TarifaModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<TarifaModel> AddAsync(TarifaModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Tarifas.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(TarifaModel model)
        {
            var entity = await _context.Tarifas.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Nombre = model.Nombre;
                entity.PermiteCambio = model.PermiteCambio;
                entity.PorcentajeReembolso = model.PorcentajeReembolso;
                entity.EquipajeMano = model.EquipajeMano;
                entity.EquipajeBodegaKgs = model.EquipajeBodegaKgs;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Tarifas.FindAsync(id);
            if (entity != null)
            {
                _context.Tarifas.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Tarifas.AnyAsync(t => t.Id == id);
        }

        public async Task<TarifaModel> GetByNombreAsync(string nombre)
        {
            var entity = await _context.Tarifas.FirstOrDefaultAsync(t => t.Nombre == nombre);
            return _mapper.ToModel(entity);
        }
    }
}