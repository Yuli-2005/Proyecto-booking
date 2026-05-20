using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class ReservaDetalleConfiguration : IEntityTypeConfiguration<ReservaDetalleEntity>
    {
        public void Configure(EntityTypeBuilder<ReservaDetalleEntity> builder)
        {
            builder.ToTable("ReservaDetalle");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.ReservaId)
                .HasColumnName("reserva_id")
                .IsRequired();

            builder.Property(e => e.VueloId)
                .HasColumnName("vuelo_id")
                .IsRequired();

            builder.Property(e => e.ClaseId)
                .HasColumnName("clase_id")
                .IsRequired();

            builder.Property(e => e.TarifaId)
                .HasColumnName("tarifa_id")
                .IsRequired();

            builder.Property(e => e.PrecioPagado)
                .HasColumnName("precio_pagado")
                .HasPrecision(10, 2)
                .IsRequired();

            // Relaciones
            builder.HasOne(e => e.Reserva)
                .WithMany(r => r.ReservaDetalles)
                .HasForeignKey(e => e.ReservaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Vuelo)
                .WithMany(v => v.ReservaDetalles)
                .HasForeignKey(e => e.VueloId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Clase)
                .WithMany(c => c.ReservaDetalles)
                .HasForeignKey(e => e.ClaseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Tarifa)
                .WithMany(t => t.ReservaDetalles)
                .HasForeignKey(e => e.TarifaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints
            builder.ToTable(t => t.HasCheckConstraint("CK_PrecioPagado", "precio_pagado >= 0"));
        }
    }
}