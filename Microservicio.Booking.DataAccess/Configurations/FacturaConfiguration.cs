using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class FacturaConfiguration : IEntityTypeConfiguration<FacturaEntity>
    {
        public void Configure(EntityTypeBuilder<FacturaEntity> builder)
        {
            builder.ToTable("Factura");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.ReservaId)
                .HasColumnName("reserva_id")
                .IsRequired();

            builder.Property(e => e.NumeroFactura)
                .HasColumnName("numero_factura")
                .HasMaxLength(20)
                .IsRequired();

            builder.HasIndex(e => e.NumeroFactura).IsUnique();

            builder.Property(e => e.Monto)
                .HasColumnName("monto")
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(e => e.FechaEmision)
                .HasColumnName("fecha_emision")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(e => e.PdfUrl)
                .HasColumnName("pdf_url")
                .HasMaxLength(500)
                .IsRequired(false);

            // Relaciones
            builder.HasOne(e => e.Reserva)
                .WithOne(r => r.Factura)
                .HasForeignKey<FacturaEntity>(e => e.ReservaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints
            builder.ToTable(t => t.HasCheckConstraint("CK_MontoFactura", "monto >= 0"));
        }
    }
}