using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class TarifaConfiguration : IEntityTypeConfiguration<TarifaEntity>
    {
        public void Configure(EntityTypeBuilder<TarifaEntity> builder)
        {
            builder.ToTable("Tarifa");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.PermiteCambio)
                .HasColumnName("permite_cambio")
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(e => e.PorcentajeReembolso)
                .HasColumnName("porcentaje_reembolso")
                .HasPrecision(3, 2)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(e => e.EquipajeMano)
                .HasColumnName("equipaje_mano")
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(e => e.EquipajeBodegaKgs)
                .HasColumnName("equipaje_bodega_kgs")
                .IsRequired()
                .HasDefaultValue(0);
        }
    }
}