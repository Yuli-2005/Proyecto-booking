using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class VueloConfiguration : IEntityTypeConfiguration<VueloEntity>
    {
        public void Configure(EntityTypeBuilder<VueloEntity> builder)
        {
            builder.ToTable("Vuelo");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.NumeroVuelo)
                .HasColumnName("numero_vuelo")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(e => e.AerolineaId)
                .HasColumnName("aerolinea_id")
                .IsRequired();

            builder.Property(e => e.OrigenId)
                .HasColumnName("origen_id")
                .IsRequired();

            builder.Property(e => e.DestinoId)
                .HasColumnName("destino_id")
                .IsRequired();

            builder.Property(e => e.FechaSalida)
                .HasColumnName("fecha_salida")
                .IsRequired();

            builder.Property(e => e.FechaLlegada)
                .HasColumnName("fecha_llegada")
                .IsRequired();

            builder.Property(e => e.Duracion)
                .HasColumnName("duracion")
                .IsRequired();

            builder.Property(e => e.AvionId)
                .HasColumnName("avion_id")
                .IsRequired();

            builder.Property(e => e.Estado)
                .HasColumnName("estado")
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("programado");

            // Relaciones
            builder.HasOne(e => e.Aerolinea)
                .WithMany(a => a.Vuelos)
                .HasForeignKey(e => e.AerolineaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Origen)
                .WithMany(a => a.VuelosOrigen)
                .HasForeignKey(e => e.OrigenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Destino)
                .WithMany(a => a.VuelosDestino)
                .HasForeignKey(e => e.DestinoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Avion)
                .WithMany(a => a.Vuelos)
                .HasForeignKey(e => e.AvionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints
            builder.ToTable(t => t.HasCheckConstraint("CK_Vuelo_Fechas", "fecha_llegada > fecha_salida"));
        }
    }
}