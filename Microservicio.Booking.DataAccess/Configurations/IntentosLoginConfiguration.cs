using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class IntentosLoginConfiguration : IEntityTypeConfiguration<IntentosLoginEntity>
    {
        public void Configure(EntityTypeBuilder<IntentosLoginEntity> builder)
        {
            builder.ToTable("IntentosLogin");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Email)
                .IsRequired()
                .HasColumnName("email")
                .HasColumnType("VARCHAR(100)");

            builder.Property(i => i.IpAddress)
                .IsRequired()
                .HasColumnName("ip_address")
                .HasColumnType("VARCHAR(45)");

            builder.Property(i => i.Exitoso)
                .IsRequired()
                .HasColumnName("exitoso")
                .HasColumnType("BIT");

            builder.Property(i => i.FechaHora)
                .IsRequired()
                .HasColumnName("fecha_hora")
                .HasColumnType("DATETIME")
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
