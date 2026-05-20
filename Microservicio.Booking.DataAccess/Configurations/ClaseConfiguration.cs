using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class ClaseConfiguration : IEntityTypeConfiguration<ClaseEntity>
    {
        public void Configure(EntityTypeBuilder<ClaseEntity> builder)
        {
            builder.ToTable("Clase");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(e => e.FactorPrecio)
                .HasColumnName("factor_precio")
                .HasPrecision(3, 2)
                .IsRequired();
        }
    }
}