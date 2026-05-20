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
    public class PasajeroDataService : IPasajeroDataService
    {
        private readonly BookingDbContext _context;
        private readonly PasajeroDataMapper _mapper;

        public PasajeroDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new PasajeroDataMapper();
        }

        public async Task<PasajeroModel> GetByIdAsync(int id)
        {
            var entity = await _context.Pasajeros.FindAsync(id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<PasajeroModel>> GetAllAsync()
        {
            var entities = await _context.Pasajeros.ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<PasajeroModel>> GetPagedAsync(PasajeroFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Pasajeros.AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.Nombre))
                    query = query.Where(p => p.Nombre.Contains(filtro.Nombre));
                if (!string.IsNullOrEmpty(filtro.Apellido))
                    query = query.Where(p => p.Apellido.Contains(filtro.Apellido));
                if (!string.IsNullOrEmpty(filtro.NumeroDocumento))
                    query = query.Where(p => p.NumeroDocumento == filtro.NumeroDocumento);
                if (filtro.ReservaId.HasValue)
                    query = query.Where(p => p.ReservaId == filtro.ReservaId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<PasajeroModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PasajeroModel> AddAsync(PasajeroModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Pasajeros.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(PasajeroModel model)
        {
            var entity = await _context.Pasajeros.FindAsync(model.Id);
            if (entity != null)
            {
                entity.ReservaId = model.ReservaId;
                entity.Nombre = model.Nombre;
                entity.Apellido = model.Apellido;
                entity.NumeroDocumento = model.NumeroDocumento;
                entity.FechaNacimiento = model.FechaNacimiento;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Pasajeros.FindAsync(id);
            if (entity != null)
            {
                _context.Pasajeros.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Pasajeros.AnyAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<PasajeroModel>> GetByReservaIdAsync(int reservaId)
        {
            var entities = await _context.Pasajeros.Where(p => p.ReservaId == reservaId).ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PasajeroModel> GetByDocumentoAsync(string numeroDocumento)
        {
            var entity = await _context.Pasajeros.FirstOrDefaultAsync(p => p.NumeroDocumento == numeroDocumento);
            return _mapper.ToModel(entity);
        }
    }
}