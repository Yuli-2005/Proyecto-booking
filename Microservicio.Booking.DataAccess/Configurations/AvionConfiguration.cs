using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class AvionConfiguration : IEntityTypeConfiguration<AvionEntity>
    {
        public void Configure(EntityTypeBuilder<AvionEntity> builder)
        {
            builder.ToTable("Avion");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.Matricula)
                .HasColumnName("matricula")
                .HasMaxLength(20)
                .IsRequired();

            builder.HasIndex(e => e.Matricula).IsUnique();

            builder.Property(e => e.Modelo)
                .HasColumnName("modelo")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.CapacidadTotal)
                .HasColumnName("capacidad_total")
                .IsRequired();

            builder.Property(e => e.AerolineaId)
                .HasColumnName("aerolinea_id")
                .IsRequired();

            // Relaciones
            builder.HasOne(e => e.Aerolinea)
                .WithMany(a => a.Aviones)
                .HasForeignKey(e => e.AerolineaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints
            builder.ToTable(t => t.HasCheckConstraint("CK_Avion_CapacidadTotal", "capacidad_total >= 0"));
        }
    }
}