using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class PasajeroConfiguration : IEntityTypeConfiguration<PasajeroEntity>
    {
        public void Configure(EntityTypeBuilder<PasajeroEntity> builder)
        {
            builder.ToTable("Pasajero");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.ReservaId)
                .HasColumnName("reserva_id")
                .IsRequired();

            builder.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.Apellido)
                .HasColumnName("apellido")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.NumeroDocumento)
                .HasColumnName("numero_documento")
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(e => e.FechaNacimiento)
                .HasColumnName("fecha_nacimiento")
                .IsRequired();

            // Relaciones
            builder.HasOne(e => e.Reserva)
                .WithMany(r => r.Pasajeros)
                .HasForeignKey(e => e.ReservaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Constraints
            builder.ToTable(t => t.HasCheckConstraint("CK_FechaNacimiento", "fecha_nacimiento <= GETDATE()"));
        }
    }
}