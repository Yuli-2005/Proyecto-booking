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
    public class AerolineaDataService : IAerolineaDataService
    {
        private readonly BookingDbContext _context;
        private readonly AerolineaDataMapper _mapper;

        public AerolineaDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new AerolineaDataMapper();
        }

        public async Task<AerolineaModel> GetByIdAsync(int id)
        {
            var entity = await _context.Aerolineas.FindAsync(id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<AerolineaModel>> GetAllAsync()
        {
            var entities = await _context.Aerolineas.ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<AerolineaModel>> GetPagedAsync(AerolineaFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Aerolineas.AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.Nombre))
                    query = query.Where(a => a.Nombre.Contains(filtro.Nombre));
                if (!string.IsNullOrEmpty(filtro.CodigoIata))
                    query = query.Where(a => a.CodigoIata == filtro.CodigoIata);
                if (!string.IsNullOrEmpty(filtro.Pais))
                    query = query.Where(a => a.Pais.Contains(filtro.Pais));
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<AerolineaModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<AerolineaModel> AddAsync(AerolineaModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Aerolineas.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(AerolineaModel model)
        {
            var entity = await _context.Aerolineas.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Nombre = model.Nombre;
                entity.CodigoIata = model.CodigoIata;
                entity.Pais = model.Pais;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Aerolineas.FindAsync(id);
            if (entity != null)
            {
                _context.Aerolineas.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Aerolineas.AnyAsync(a => a.Id == id);
        }

        public async Task<AerolineaModel> GetByCodigoIataAsync(string codigoIata)
        {
            var entity = await _context.Aerolineas.FirstOrDefaultAsync(a => a.CodigoIata == codigoIata);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<AerolineaModel>> GetByPaisAsync(string pais)
        {
            var entities = await _context.Aerolineas.Where(a => a.Pais == pais).ToListAsync();
            return entities.Select(_mapper.ToModel);
        }
    }
}