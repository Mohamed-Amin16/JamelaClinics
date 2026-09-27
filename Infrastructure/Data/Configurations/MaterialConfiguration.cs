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
    public class MaterialConfiguration : IEntityTypeConfiguration<Material>
    {
        public void Configure(EntityTypeBuilder<Material> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(m => m.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            
            builder.Property(m => m.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
            
            builder.Property(m => m.Description)
                .HasMaxLength(500);

            builder.HasMany(m => m.AppointmentMaterials)
                .WithOne(am => am.Material)
                .HasForeignKey(am => am.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
