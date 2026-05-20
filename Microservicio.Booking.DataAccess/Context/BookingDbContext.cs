using Microsoft.EntityFrameworkCore;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataAccess.Configurations;

namespace Microservicio.Booking.DataAccess.Context
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options)
            : base(options)
        {
        }

        // DbSets para cada entidad
        public DbSet<AuditoriaEntity> Auditorias { get; set; }
        public DbSet<UsuarioEntity> Usuarios { get; set; }
        public DbSet<AerolineaEntity> Aerolineas { get; set; }
        public DbSet<AeropuertoEntity> Aeropuertos { get; set; }
        public DbSet<AvionEntity> Aviones { get; set; }
        public DbSet<ClaseEntity> Clases { get; set; }
        public DbSet<TarifaEntity> Tarifas { get; set; }
        public DbSet<VueloEntity> Vuelos { get; set; }
        public DbSet<ReservaEntity> Reservas { get; set; }
        public DbSet<ReservaDetalleEntity> ReservaDetalles { get; set; }
        public DbSet<PasajeroEntity> Pasajeros { get; set; }
        public DbSet<CheckinEntity> Checkins { get; set; }
        public DbSet<FacturaEntity> Facturas { get; set; }
        public DbSet<IntentosLoginEntity> IntentosLogins { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
              ///////////////////////////////////// ¡VULNERABILIDAD! Usando la cadena de Azure con credenciales visibles//////////////////////////////////////////
                optionsBuilder.UseSqlServer("Server=tcp:booking-server-galarza.database.windows.net,1433;Initial Catalog=BookingDB;Persist Security" +
        " Info=False;" + "User ID=admin_booking;Password=Yuli@2005;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplicar todas las configuraciones
            modelBuilder.ApplyConfiguration(new AuditoriaConfiguration());  
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
            modelBuilder.ApplyConfiguration(new AerolineaConfiguration());
            modelBuilder.ApplyConfiguration(new AeropuertoConfiguration());
            modelBuilder.ApplyConfiguration(new AvionConfiguration());
            modelBuilder.ApplyConfiguration(new ClaseConfiguration());
            modelBuilder.ApplyConfiguration(new TarifaConfiguration());
            modelBuilder.ApplyConfiguration(new VueloConfiguration());
            modelBuilder.ApplyConfiguration(new ReservaConfiguration());
            modelBuilder.ApplyConfiguration(new ReservaDetalleConfiguration());
            modelBuilder.ApplyConfiguration(new PasajeroConfiguration());
            modelBuilder.ApplyConfiguration(new CheckinConfiguration());
            modelBuilder.ApplyConfiguration(new FacturaConfiguration());
            modelBuilder.ApplyConfiguration(new IntentosLoginConfiguration());
        }
    }
}