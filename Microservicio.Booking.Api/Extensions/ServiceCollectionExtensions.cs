using Microsoft.Extensions.DependencyInjection;
using Microservicio.Booking.Business.Interfaces;
using Microservicio.Booking.Business.Services;
using Microservicio.Booking.DataManagement.Interfaces;
using Microservicio.Booking.DataManagement.Services;

namespace Microservicio.Booking.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Data Management
            services.AddScoped<IUsuarioDataService, UsuarioDataService>();
            
            // Business Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IAerolineaService, AerolineaService>();
            services.AddScoped<IAeropuertoService, AeropuertoService>();
            services.AddScoped<IAvionService, AvionService>();
            services.AddScoped<IClaseService, ClaseService>();
            services.AddScoped<ITarifaService, TarifaService>();
            services.AddScoped<IVueloService, VueloService>();
            services.AddScoped<IReservaService, ReservaService>();
            services.AddScoped<IReservaDetalleService, ReservaDetalleService>();
            services.AddScoped<IPasajeroService, PasajeroService>();
            services.AddScoped<ICheckinService, CheckinService>();
            services.AddScoped<IFacturaService, FacturaService>();

            return services;
        }
    }
}
