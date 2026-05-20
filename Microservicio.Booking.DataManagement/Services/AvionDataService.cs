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
    public class AvionDataService : IAvionDataService
    {
        private readonly BookingDbContext _context;
        private readonly AvionDataMapper _mapper;

        public AvionDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new AvionDataMapper();
        }

        public async Task<AvionModel> GetByIdAsync(int id)
        {
            var entity = await _context.Aviones
                .Include(a => a.Aerolinea)
                .FirstOrDefaultAsync(a => a.Id == id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<AvionModel>> GetAllAsync()
        {
            var entities = await _context.Aviones
                .Include(a => a.Aerolinea)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<AvionModel>> GetPagedAsync(AvionFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Aviones.Include(a => a.Aerolinea).AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.Matricula))
                    query = query.Where(a => a.Matricula.Contains(filtro.Matricula));
                if (!string.IsNullOrEmpty(filtro.Modelo))
                    query = query.Where(a => a.Modelo.Contains(filtro.Modelo));
                if (filtro.AerolineaId.HasValue)
                    query = query.Where(a => a.AerolineaId == filtro.AerolineaId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<AvionModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<AvionModel> AddAsync(AvionModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Aviones.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(AvionModel model)
        {
            var entity = await _context.Aviones.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Matricula = model.Matricula;
                entity.Modelo = model.Modelo;
                entity.CapacidadTotal = model.CapacidadTotal;
                entity.AerolineaId = model.AerolineaId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Aviones.FindAsync(id);
            if (entity != null)
            {
                _context.Aviones.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Aviones.AnyAsync(a => a.Id == id);
        }

        public async Task<AvionModel> GetByMatriculaAsync(string matricula)
        {
            var entity = await _context.Aviones
                .Include(a => a.Aerolinea)
                .FirstOrDefaultAsync(a => a.Matricula == matricula);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<AvionModel>> GetByAerolineaIdAsync(int aerolineaId)
        {
            var entities = await _context.Aviones
                .Where(a => a.AerolineaId == aerolineaId)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<IEnumerable<AvionModel>> GetByModeloAsync(string modelo)
        {
            var entities = await _context.Aviones
                .Where(a => a.Modelo == modelo)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }
    }
}