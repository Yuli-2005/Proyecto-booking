using System;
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
    public class CheckinDataService : ICheckinDataService
    {
        private readonly BookingDbContext _context;
        private readonly CheckinDataMapper _mapper;

        public CheckinDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new CheckinDataMapper();
        }

        public async Task<CheckinModel> GetByIdAsync(int id)
        {
            var entity = await _context.Checkins
                .Include(c => c.Pasajero)
                .FirstOrDefaultAsync(c => c.Id == id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<CheckinModel>> GetAllAsync()
        {
            var entities = await _context.Checkins
                .Include(c => c.Pasajero)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<CheckinModel>> GetPagedAsync(CheckinFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Checkins
                .Include(c => c.Pasajero)
                .AsQueryable();

            if (filtro != null)
            {
                if (filtro.ReservaDetalleId.HasValue)
                    query = query.Where(c => c.ReservaDetalleId == filtro.ReservaDetalleId.Value);
                if (filtro.PasajeroId.HasValue)
                    query = query.Where(c => c.PasajeroId == filtro.PasajeroId.Value);
                if (!string.IsNullOrEmpty(filtro.Metodo))
                    query = query.Where(c => c.Metodo == filtro.Metodo);
                if (!string.IsNullOrEmpty(filtro.Estado))
                    query = query.Where(c => c.Estado == filtro.Estado);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<CheckinModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<CheckinModel> AddAsync(CheckinModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Checkins.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(CheckinModel model)
        {
            var entity = await _context.Checkins.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Metodo = model.Metodo;
                entity.Estado = model.Estado;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Checkins.FindAsync(id);
            if (entity != null)
            {
                _context.Checkins.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Checkins.AnyAsync(c => c.Id == id);
        }

        public async Task<CheckinModel> GetByReservaDetalleAndPasajeroAsync(int reservaDetalleId, int pasajeroId)
        {
            var entity = await _context.Checkins
                .Include(c => c.Pasajero)
                .FirstOrDefaultAsync(c => c.ReservaDetalleId == reservaDetalleId && c.PasajeroId == pasajeroId);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<CheckinModel>> GetByReservaDetalleIdAsync(int reservaDetalleId)
        {
            var entities = await _context.Checkins
                .Include(c => c.Pasajero)
                .Where(c => c.ReservaDetalleId == reservaDetalleId)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<IEnumerable<CheckinModel>> GetByPasajeroIdAsync(int pasajeroId)
        {
            var entities = await _context.Checkins
                .Include(c => c.ReservaDetalle)
                .Where(c => c.PasajeroId == pasajeroId)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<bool> HasCheckinAsync(int reservaDetalleId, int pasajeroId)
        {
            return await _context.Checkins.AnyAsync(c => c.ReservaDetalleId == reservaDetalleId && c.PasajeroId == pasajeroId);
        }

        public async Task<CheckinModel> RealizarCheckinAsync(int reservaDetalleId, int pasajeroId, string metodo)
        {
            var checkin = new CheckinEntity
            {
                ReservaDetalleId = reservaDetalleId,
                PasajeroId = pasajeroId,
                HoraCheckin = DateTime.Now,
                Metodo = metodo,
                Estado = "completado"
            };

            await _context.Checkins.AddAsync(checkin);
            await _context.SaveChangesAsync();

            return _mapper.ToModel(checkin);
        }
    }
}