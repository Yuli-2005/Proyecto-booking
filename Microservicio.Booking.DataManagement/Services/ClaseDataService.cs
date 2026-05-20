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
    public class ClaseDataService : IClaseDataService
    {
        private readonly BookingDbContext _context;
        private readonly ClaseDataMapper _mapper;

        public ClaseDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new ClaseDataMapper();
        }

        public async Task<ClaseModel> GetByIdAsync(int id)
        {
            var entity = await _context.Clases.FindAsync(id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<ClaseModel>> GetAllAsync()
        {
            var entities = await _context.Clases.ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<ClaseModel>> GetPagedAsync(ClaseFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Clases.AsQueryable();

            if (filtro != null && !string.IsNullOrEmpty(filtro.Nombre))
                query = query.Where(c => c.Nombre.Contains(filtro.Nombre));

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<ClaseModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ClaseModel> AddAsync(ClaseModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Clases.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(ClaseModel model)
        {
            var entity = await _context.Clases.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Nombre = model.Nombre;
                entity.FactorPrecio = model.FactorPrecio;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Clases.FindAsync(id);
            if (entity != null)
            {
                _context.Clases.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Clases.AnyAsync(c => c.Id == id);
        }

        public async Task<ClaseModel> GetByNombreAsync(string nombre)
        {
            var entity = await _context.Clases.FirstOrDefaultAsync(c => c.Nombre == nombre);
            return _mapper.ToModel(entity);
        }
    }
}