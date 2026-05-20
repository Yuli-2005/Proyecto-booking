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
    public class ReservaDataService : IReservaDataService
    {
        private readonly BookingDbContext _context;
        private readonly ReservaDataMapper _mapper;

        public ReservaDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new ReservaDataMapper();
        }

        public async Task<ReservaModel> GetByIdAsync(int id)
        {
            var entity = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Vuelo)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Clase)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Tarifa)
                .Include(r => r.Pasajeros)
                .Include(r => r.Factura)
                .FirstOrDefaultAsync(r => r.Id == id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<ReservaModel>> GetAllAsync()
        {
            var entities = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.ReservaDetalles)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<ReservaModel>> GetPagedAsync(ReservaFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Reservas
                .Include(r => r.Usuario)
                .AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.CodigoReserva))
                    query = query.Where(r => r.CodigoReserva.Contains(filtro.CodigoReserva));
                if (filtro.UsuarioId.HasValue)
                    query = query.Where(r => r.UsuarioId == filtro.UsuarioId.Value);
                if (!string.IsNullOrEmpty(filtro.Estado))
                    query = query.Where(r => r.Estado == filtro.Estado);
                if (filtro.FechaDesde.HasValue)
                    query = query.Where(r => r.FechaReserva >= filtro.FechaDesde.Value);
                if (filtro.FechaHasta.HasValue)
                    query = query.Where(r => r.FechaReserva <= filtro.FechaHasta.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<ReservaModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ReservaModel> AddAsync(ReservaModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Reservas.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(ReservaModel model)
        {
            var entity = await _context.Reservas.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Estado = model.Estado;
                entity.TotalPrecio = model.TotalPrecio;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Reservas.FindAsync(id);
            if (entity != null)
            {
                _context.Reservas.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Reservas.AnyAsync(r => r.Id == id);
        }

        public async Task<ReservaModel> GetByCodigoReservaAsync(string codigoReserva)
        {
            var entity = await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Vuelo)
                .Include(r => r.Pasajeros)
                .Include(r => r.Factura)
                .FirstOrDefaultAsync(r => r.CodigoReserva == codigoReserva);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<ReservaModel>> GetByUsuarioIdAsync(int usuarioId)
        {
            var entities = await _context.Reservas
                .Include(r => r.ReservaDetalles)
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<IEnumerable<ReservaModel>> GetByEstadoAsync(string estado)
        {
            var entities = await _context.Reservas
                .Include(r => r.Usuario)
                .Where(r => r.Estado == estado)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<decimal> GetTotalGastadoByUsuarioIdAsync(int usuarioId)
        {
            return await _context.Reservas
                .Where(r => r.UsuarioId == usuarioId && r.Estado == "confirmada")
                .SumAsync(r => r.TotalPrecio);
        }

        public async Task<ReservaModel> CrearReservaCompletaAsync(ReservaModel model)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Crear reserva
                var reservaEntity = new ReservaEntity
                {
                    CodigoReserva = model.CodigoReserva,
                    UsuarioId = model.UsuarioId,
                    FechaReserva = DateTime.Now,
                    Estado = "pendiente",
                    TotalPrecio = model.TotalPrecio
                };
                await _context.Reservas.AddAsync(reservaEntity);
                await _context.SaveChangesAsync();

                // Crear detalles
                foreach (var detalle in model.Detalles)
                {
                    var detalleEntity = new ReservaDetalleEntity
                    {
                        ReservaId = reservaEntity.Id,
                        VueloId = detalle.VueloId,
                        ClaseId = detalle.ClaseId,
                        TarifaId = detalle.TarifaId,
                        PrecioPagado = detalle.PrecioPagado
                    };
                    await _context.ReservaDetalles.AddAsync(detalleEntity);
                }

                // Crear pasajeros
                foreach (var pasajero in model.Pasajeros)
                {
                    var pasajeroEntity = new PasajeroEntity
                    {
                        ReservaId = reservaEntity.Id,
                        Nombre = pasajero.Nombre,
                        Apellido = pasajero.Apellido,
                        NumeroDocumento = pasajero.NumeroDocumento,
                        FechaNacimiento = pasajero.FechaNacimiento
                    };
                    await _context.Pasajeros.AddAsync(pasajeroEntity);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                model.Id = reservaEntity.Id;
                return model;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<ReservaModel> CancelarReservaAsync(int id, string motivo)
        {
            var entity = await _context.Reservas.FindAsync(id);
            if (entity != null && entity.Estado != "cancelada")
            {
                entity.Estado = "cancelada";
                await _context.SaveChangesAsync();
            }
            return _mapper.ToModel(entity);
        }
    }
}