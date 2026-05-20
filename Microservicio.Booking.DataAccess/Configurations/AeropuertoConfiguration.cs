using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class AeropuertoConfiguration : IEntityTypeConfiguration<AeropuertoEntity>
    {
        public void Configure(EntityTypeBuilder<AeropuertoEntity> builder)
        {
            builder.ToTable("Aeropuerto");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.CodigoIata)
                .HasColumnName("codigo_iata")
                .HasMaxLength(3)
                .IsRequired();

            builder.HasIndex(e => e.CodigoIata).IsUnique();

            builder.Property(e => e.Ciudad)
                .HasColumnName("ciudad")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.Pais)
                .HasColumnName("pais")
                .HasMaxLength(50)
                .IsRequired();
        }
    }
}