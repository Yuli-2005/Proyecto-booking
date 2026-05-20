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
    public class UsuarioDataService : IUsuarioDataService
    {
        private readonly BookingDbContext _context;
        private readonly UsuarioDataMapper _mapper;

        public UsuarioDataService(BookingDbContext context)
        {
            _context = context;
            _mapper = new UsuarioDataMapper();
        }

        public async Task<UsuarioModel> GetByIdAsync(int id)
        {
            var entity = await _context.Usuarios.FindAsync(id);
            return _mapper.ToModel(entity);
        }

        public async Task<IEnumerable<UsuarioModel>> GetAllAsync()
        {
            var entities = await _context.Usuarios.ToListAsync();
            return entities.Select(_mapper.ToModel);
        }

        public async Task<PagedResult<UsuarioModel>> GetPagedAsync(UsuarioFiltroModel filtro, int pageNumber, int pageSize)
        {
            var query = _context.Usuarios.AsQueryable();

            if (filtro != null)
            {
                if (!string.IsNullOrEmpty(filtro.Nombre))
                    query = query.Where(u => u.Nombre.Contains(filtro.Nombre));
                if (!string.IsNullOrEmpty(filtro.Email))
                    query = query.Where(u => u.Email.Contains(filtro.Email));
                if (!string.IsNullOrEmpty(filtro.Rol))
                    query = query.Where(u => u.Rol == filtro.Rol);
                if (filtro.Activo.HasValue)
                    query = query.Where(u => u.Activo == filtro.Activo.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<UsuarioModel>
            {
                Items = items.Select(_mapper.ToModel).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<UsuarioModel> AddAsync(UsuarioModel model)
        {
            var entity = _mapper.ToEntity(model);
            await _context.Usuarios.AddAsync(entity);
            await _context.SaveChangesAsync();
            model.Id = entity.Id;
            return model;
        }

        public async Task UpdateAsync(UsuarioModel model)
        {
            var entity = await _context.Usuarios.FindAsync(model.Id);
            if (entity != null)
            {
                entity.Nombre = model.Nombre;
                entity.Email = model.Email;
                entity.Telefono = model.Telefono;
                entity.Password = model.Password;
                entity.Documento = model.Documento;
                entity.Rol = model.Rol;
                entity.Activo = model.Activo;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Usuarios.FindAsync(id);
            if (entity != null)
            {
                _context.Usuarios.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Usuarios.AnyAsync(u => u.Id == id);
        }

        public async Task<UsuarioModel> GetByEmailAsync(string email)
        {
            var entity = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
            return _mapper.ToModel(entity);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var emailLimpio = email?.Trim().ToLower() ?? "";
            return await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == emailLimpio);
        }

        public async Task<UsuarioModel> LoginAsync(string email, string password)
        {
            var entity = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email && u.Password == password && u.Activo == true);
            return _mapper.ToModel(entity);
        }

        public async Task UpdateUltimoAccesoAsync(int id)
        {
            var entity = await _context.Usuarios.FindAsync(id);
            if (entity != null)
            {
                entity.UltimoAcceso = System.DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<UsuarioModel>> GetByRolAsync(string rol)
        {
            var entities = await _context.Usuarios.Where(u => u.Rol == rol).ToListAsync();
            return entities.Select(_mapper.ToModel);
        }
    }
}