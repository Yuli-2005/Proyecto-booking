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
    public class AeropuertoDataService : IAeropuertoDataService
    {
        private readonly BookingDbContext _context;
        private readonly AeropuertoDataMapper _mapper;

        public AeropuertoDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new AeropuertoDataMapper();
        }

        public async Task<AeropuertoModel> GetByIdAsync(int id)
        {
            var entity = await _context.Aeropuertos.FindAsync(id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<AeropuertoModel>> GetAllAsync()
        {
            var entities = await _context.Aeropuertos.ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<AeropuertoModel>> GetPagedAsync(AeropuertoFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Aeropuertos.AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.Nombre))
                    query = query.Where(a => a.Nombre.Contains(filtro.Nombre));
                if (!string.IsNullOrEmpty(filtro.CodigoIata))
                    query = query.Where(a => a.CodigoIata == filtro.CodigoIata);
                if (!string.IsNullOrEmpty(filtro.Ciudad))
                    query = query.Where(a => a.Ciudad.Contains(filtro.Ciudad));
                if (!string.IsNullOrEmpty(filtro.Pais))
                    query = query.Where(a => a.Pais.Contains(filtro.Pais));
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<AeropuertoModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<AeropuertoModel> AddAsync(AeropuertoModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Aeropuertos.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(AeropuertoModel model)
        {
            var entity = await _context.Aeropuertos.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Nombre = model.Nombre;
                entity.CodigoIata = model.CodigoIata;
                entity.Ciudad = model.Ciudad;
                entity.Pais = model.Pais;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Aeropuertos.FindAsync(id);
            if (entity != null)
            {
                _context.Aeropuertos.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Aeropuertos.AnyAsync(a => a.Id == id);
        }

        public async Task<AeropuertoModel> GetByCodigoIataAsync(string codigoIata)
        {
            var entity = await _context.Aeropuertos.FirstOrDefaultAsync(a => a.CodigoIata == codigoIata);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<AeropuertoModel>> GetByCiudadAsync(string ciudad)
        {
            var entities = await _context.Aeropuertos.Where(a => a.Ciudad == ciudad).ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<IEnumerable<AeropuertoModel>> GetByPaisAsync(string pais)
        {
            var entities = await _context.Aeropuertos.Where(a => a.Pais == pais).ToListAsync();
            return entities.Select(_mapper.ToModel);
        }
    }
}