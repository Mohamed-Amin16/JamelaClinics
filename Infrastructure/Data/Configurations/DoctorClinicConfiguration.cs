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
    public class DoctorClinicConfiguration : IEntityTypeConfiguration<DoctorClinic>
    {
        public void Configure(EntityTypeBuilder<DoctorClinic> builder)
        {
            builder.HasKey(dc => dc.Id);

            builder.Property(dc => dc.DoctorPercentage)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(dc => dc.CenterPercentage)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(dc => dc.Doctor)
                .WithMany(d => d.DoctorClinics)
                .HasForeignKey(dc => dc.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(dc => dc.Clinic)
                .WithMany(c => c.DoctorClinics)
                .HasForeignKey(dc => dc.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(dc => new { dc.DoctorId, dc.ClinicId }).IsUnique();
        }
    }
}
