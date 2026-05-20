using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class CheckinConfiguration : IEntityTypeConfiguration<CheckinEntity>
    {
        public void Configure(EntityTypeBuilder<CheckinEntity> builder)
        {
            builder.ToTable("Checkin");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.ReservaDetalleId)
                .HasColumnName("reserva_detalle_id")
                .IsRequired();

            builder.Property(e => e.PasajeroId)
                .HasColumnName("pasajero_id")
                .IsRequired();

            builder.Property(e => e.HoraCheckin)
                .HasColumnName("hora_checkin")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(e => e.Metodo)
                .HasColumnName("metodo")
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("online");

            builder.Property(e => e.Estado)
                .HasColumnName("estado")
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("pendiente");

            // Relaciones
            builder.HasOne(e => e.ReservaDetalle)
                .WithMany(rd => rd.Checkins)
                .HasForeignKey(e => e.ReservaDetalleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Pasajero)
                .WithMany(p => p.Checkins)
                .HasForeignKey(e => e.PasajeroId)
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints
            builder.HasIndex(e => new { e.ReservaDetalleId, e.PasajeroId })
                .IsUnique()
                .HasDatabaseName("UQ_Checkin");
        }
    }
}