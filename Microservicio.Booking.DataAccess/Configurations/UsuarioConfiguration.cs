using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<UsuarioEntity>
    {
        public void Configure(EntityTypeBuilder<UsuarioEntity> builder)
        {
            builder.ToTable("Usuario");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(e => e.Email).IsUnique();

            builder.Property(e => e.Telefono)
                .HasColumnName("telefono")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(e => e.Password)
                .HasColumnName("password")
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(e => e.Documento)
                .HasColumnName("documento")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(e => e.Rol)
                .HasColumnName("rol")
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("CLIENTE");

            builder.Property(e => e.FechaRegistro)
                .HasColumnName("fecha_registro")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(e => e.UltimoAcceso)
                .HasColumnName("ultimo_acceso")
                .IsRequired(false);

            builder.Property(e => e.Activo)
                .HasColumnName("activo")
                .IsRequired()
                .HasDefaultValue(true);
        }
    }
}