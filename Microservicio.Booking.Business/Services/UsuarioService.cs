using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Usuario;
using Microservicio.Booking.Business.Mappers;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;

namespace Microservicio.Booking.Business.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly BookingDbContext _context;

        public UsuarioService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<UsuarioResponse> GetByIdAsync(int id)
        {
            var entity = await _context.Usuarios.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Usuario con ID {id} no encontrado");
                
            return UsuarioBusinessMapper.ToResponse(entity);
        }

        public async Task<IEnumerable<UsuarioResponse>> GetAllAsync()
        {
            var entities = await _context.Usuarios.ToListAsync();
            return entities.Select(UsuarioBusinessMapper.ToResponse);
        }

        public async Task<UsuarioResponse> CreateAsync(CrearUsuarioRequest request)
        {
            var exists = await _context.Usuarios.AnyAsync(u => u.Email == request.Email);
            if (exists)
                throw new BusinessException("El email ya está en uso");
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Validación de dominio por rol
            var rol = (request.Rol ?? "CLIENTE").ToUpper();
            if (rol == "ADMIN" || rol == "DBA" || rol == "VENDEDOR")
            {
                if (!request.Email.ToLower().EndsWith("@booking.com"))
                {
                    throw new BusinessException($"El email para el rol {rol} debe pertenecer al dominio @booking.com");
                }
            }

            var entity = UsuarioBusinessMapper.ToEntity(request);
            // Hash password
            entity.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);

            _context.Usuarios.Add(entity);
            await _context.SaveChangesAsync();

            return UsuarioBusinessMapper.ToResponse(entity);
        }

        public async Task UpdateAsync(ActualizarUsuarioRequest request)
        {
            var entity = await _context.Usuarios.FindAsync(request.Id);
            if (entity == null)
                throw new NotFoundException($"Usuario con ID {request.Id} no encontrado");

            entity.Nombre = request.Nombre;
            entity.Telefono = request.Telefono;
            entity.Documento = request.Documento;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Usuarios.FindAsync(id);
            if (entity == null)
                throw new NotFoundException($"Usuario con ID {id} no encontrado");

            _context.Usuarios.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
