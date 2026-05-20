using System;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.DTOs.Auth;
using Microservicio.Booking.Business.DTOs.Usuario;
using Microservicio.Booking.Business.Exceptions;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Interfaces;
using Microservicio.Booking.DataManagement.Models;
using BCrypt.Net;

namespace Microservicio.Booking.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioDataService _usuarioService;
        private readonly BookingDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(IUsuarioDataService usuarioService, BookingDbContext context, IConfiguration config)
        {
            _usuarioService = usuarioService;
            _context = context;
            _config = config;
        }

        public async Task<UsuarioResponse> RegisterAsync(CrearUsuarioRequest request)
        {
            var emailLimpio = request.Email?.Trim().ToLower() ?? "";
            var nombreLimpio = request.Nombre?.Trim().Replace("\r", "").Replace("\n", " ") ?? "";
            var telefonoLimpio = request.Telefono?.Trim() ?? "";
            var documentoLimpio = request.Documento?.Trim() ?? "";

            if (await _usuarioService.EmailExistsAsync(emailLimpio))
                throw new BusinessException("El email ya está registrado.");

            // Validación extra de seguridad (Sugerencia del profesor)
            if (!EsPasswordSegura(request.Password))
                throw new BusinessException("La contraseña no cumple con los requisitos de seguridad (Mayúscula, Minúscula, Número y Símbolo).");

            var nuevoUsuario = new UsuarioModel
            {
                Nombre = nombreLimpio,
                Email = emailLimpio,
                Telefono = telefonoLimpio,
                Documento = documentoLimpio,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Rol = "CLIENTE",
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            };

            var userModel = await _usuarioService.AddAsync(nuevoUsuario);

            return new UsuarioResponse
            {
                Id = userModel.Id,
                Nombre = userModel.Nombre,
                Email = userModel.Email,
                Telefono = userModel.Telefono,
                Documento = userModel.Documento,
                Rol = userModel.Rol,
                Activo = userModel.Activo,
                FechaRegistro = userModel.FechaRegistro,
                UltimoAcceso = userModel.UltimoAcceso
            };
        }

        private bool EsPasswordSegura(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return false;
            if (password.Contains(" ")) return false; // Bloqueamos espacios
            
            bool tieneMayuscula = password.Any(char.IsUpper);
            bool tieneMinuscula = password.Any(char.IsLower);
            bool tieneNumero = password.Any(char.IsDigit);
            bool tieneSimbolo = password.Any(c => !char.IsLetterOrDigit(c));

            return tieneMayuscula && tieneMinuscula && tieneNumero && tieneSimbolo;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                throw new BusinessException("Email y contraseña son requeridos.");

            var emailLimpio = request.Email.Trim().ToLower();
            var usuarioEntity = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailLimpio);

            if (usuarioEntity == null)
                throw new BusinessException("El usuario no existe.");

            if (!usuarioEntity.Activo)
                throw new BusinessException("El usuario está inactivo.");

            var passwordIngresada = request.Password.Trim();
            bool isSuccess = false;
            bool necesitaActualizarHash = false;

            System.Diagnostics.Debug.WriteLine($"--> LOGIN DEBUG: Email={emailLimpio}, PassIngresada='{passwordIngresada}'");
            System.Diagnostics.Debug.WriteLine($"--> DB DEBUG: PassEnDB='{usuarioEntity.Password}'");

            // 1. Intentar verificar contraseña
            try 
            {
                var dbPass = usuarioEntity.Password?.Trim() ?? "";
                
                // Primero intentamos BCrypt (para hashes)
                if (dbPass.StartsWith("$2"))
                {
                    isSuccess = BCrypt.Net.BCrypt.Verify(passwordIngresada, dbPass);
                    System.Diagnostics.Debug.WriteLine($"--> AUTH: Verificación BCrypt result: {isSuccess}");
                }
//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////                
                // Si no es un hash o si falló BCrypt, probamos texto plano (para el Seeder)
                if (!isSuccess)
                {
                    isSuccess = (passwordIngresada == dbPass);
                    necesitaActualizarHash = isSuccess;
                    if (isSuccess) System.Diagnostics.Debug.WriteLine("--> AUTH: Validación exitosa por texto plano.");
                }
            }
            catch (Exception ex)
            {
                // Fallback de seguridad
                var dbPass = usuarioEntity.Password?.Trim() ?? "";
                isSuccess = (passwordIngresada == dbPass);
                necesitaActualizarHash = isSuccess;
                System.Diagnostics.Debug.WriteLine($"--> AUTH ERROR/FALLBACK: {ex.Message}");
            }

            // 2. Auditoría del intento
            var intento = new IntentosLoginEntity
            {
                Email = request.Email,
                IpAddress = "127.0.0.1",
                Exitoso = isSuccess,
                FechaHora = DateTime.UtcNow
            };
            _context.IntentosLogins.Add(intento);
            await _context.SaveChangesAsync();

            if (!isSuccess)
                throw new BusinessException("Credenciales inválidas.");

            // 3. Migración Automática (Si era texto plano, lo encriptamos ahora mismo)
            if (necesitaActualizarHash)
            {
                usuarioEntity.Password = BCrypt.Net.BCrypt.HashPassword(passwordIngresada);
                await _context.SaveChangesAsync();
            }

            await _usuarioService.UpdateUltimoAccesoAsync(usuarioEntity.Id);

            // 4. Generación de Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyStr = _config["JwtSettings:Secret"];
            if (string.IsNullOrEmpty(keyStr)) 
                keyStr = "clave_secreta_super_segura_para_booking_vuelos_jwt_123456789";

            var key = Encoding.ASCII.GetBytes(keyStr);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuarioEntity.Id.ToString()),
                    new Claim(ClaimTypes.Email, usuarioEntity.Email),
                    new Claim(ClaimTypes.Role, usuarioEntity.Rol)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _config["JwtSettings:Issuer"] ?? "BookingApi",
                Audience = _config["JwtSettings:Audience"] ?? "BookingClients"
            };

            //////////////////////////////////////////////////Vulnerabilidad: Tokens expuestos///////////////////////////////////////////////////////////
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new LoginResponse
            {
                Id = usuarioEntity.Id,
                Token = tokenHandler.WriteToken(token),
                Nombre = usuarioEntity.Nombre,
                Email = usuarioEntity.Email,
                Rol = usuarioEntity.Rol,
                Telefono = usuarioEntity.Telefono,
                Documento = usuarioEntity.Documento,
                FechaRegistro = usuarioEntity.FechaRegistro
            };
        }
    }
}
