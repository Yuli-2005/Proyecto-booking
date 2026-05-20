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
    public class VueloDataService : IVueloDataService
    {
        private readonly BookingDbContext _context;
        private readonly VueloDataMapper _mapper;

        public VueloDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new VueloDataMapper();
        }

        public async Task<VueloModel> GetByIdAsync(int id)
        {
            var entity = await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .Include(v => v.Avion)
                .FirstOrDefaultAsync(v => v.Id == id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<VueloModel>> GetAllAsync()
        {
            var entities = await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<VueloModel>> GetPagedAsync(VueloFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Vuelos
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.NumeroVuelo))
                    query = query.Where(v => v.NumeroVuelo.Contains(filtro.NumeroVuelo));
                if (filtro.AerolineaId.HasValue)
                    query = query.Where(v => v.AerolineaId == filtro.AerolineaId.Value);
                if (!string.IsNullOrEmpty(filtro.Origen))
                    query = query.Where(v => v.Origen.CodigoIata == filtro.Origen);
                if (!string.IsNullOrEmpty(filtro.Destino))
                    query = query.Where(v => v.Destino.CodigoIata == filtro.Destino);
                if (!string.IsNullOrEmpty(filtro.Estado))
                    query = query.Where(v => v.Estado == filtro.Estado);
                if (filtro.FechaSalida.HasValue)
                    query = query.Where(v => v.FechaSalida.Date == filtro.FechaSalida.Value.Date);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<VueloModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<VueloModel> AddAsync(VueloModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Vuelos.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(VueloModel model)
        {
            var entity = await _context.Vuelos.FindAsync(model.Id);
            if (entity != null)
            {
                entity.NumeroVuelo = model.NumeroVuelo;
                entity.AerolineaId = model.AerolineaId;
                entity.OrigenId = model.OrigenId;
                entity.DestinoId = model.DestinoId;
                entity.FechaSalida = model.FechaSalida;
                entity.FechaLlegada = model.FechaLlegada;
                entity.Duracion = model.Duracion;
                entity.AvionId = model.AvionId;
                entity.Estado = model.Estado;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Vuelos.FindAsync(id);
            if (entity != null)
            {
                _context.Vuelos.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Vuelos.AnyAsync(v => v.Id == id);
        }

        public async Task<IEnumerable<VueloModel>> BuscarVuelosAsync(string origen, string destino, DateTime fechaSalida)
        {
            var entities = await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .Where(v => v.Origen.CodigoIata == origen
                    && v.Destino.CodigoIata == destino
                    && v.FechaSalida.Date == fechaSalida.Date
                    && v.Estado == "programado")
                .OrderBy(v => v.FechaSalida)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<IEnumerable<VueloModel>> GetByAerolineaIdAsync(int aerolineaId)
        {
            var entities = await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Where(v => v.AerolineaId == aerolineaId)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<IEnumerable<VueloModel>> GetByEstadoAsync(string estado)
        {
            var entities = await _context.Vuelos
                .Include(v => v.Aerolinea)
                .Where(v => v.Estado == estado)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<bool> HasAsientosDisponiblesAsync(int vueloId, int cantidad)
        {
            var vuelo = await _context.Vuelos
                .Include(v => v.Avion)
                .FirstOrDefaultAsync(v => v.Id == vueloId);

            if (vuelo == null || vuelo.Avion == null) return false;

            // Logica basica asumiendo 1 detalle = 1 asiento ocupado, o se puede mejorar luego
            return vuelo.Avion.CapacidadTotal >= cantidad;
        }
    }
}