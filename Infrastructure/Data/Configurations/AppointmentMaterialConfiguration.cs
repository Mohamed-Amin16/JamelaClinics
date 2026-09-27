using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data.Configurations
{

    public class AppointmentMaterialConfiguration : IEntityTypeConfiguration<AppointmentMaterial>
    {
        public void Configure(EntityTypeBuilder<AppointmentMaterial> builder)
        {
            builder.HasKey(am => am.Id);

            builder.HasIndex(am => new { am.AppointmentId, am.MaterialId })
                .IsUnique();

            builder.Property(am => am.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(am => am.UnitPriceAtUsage)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(am => am.Appointment)
                .WithMany(a => a.AppointmentMaterials)
                .HasForeignKey(am => am.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(am => am.Material)
                .WithMany(m => m.AppointmentMaterials)
                .HasForeignKey(am => am.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
