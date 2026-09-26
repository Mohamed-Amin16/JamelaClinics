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
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.UserId);

            builder.Property(d => d.UserId)
                .IsRequired();

            builder.Property(d => d.DoctorPercentage)
                .HasColumnType("decimal(5,2)");

            builder.Property(d => d.CenterPercentage)
                .HasColumnType("decimal(5,2)");
            
            builder.HasOne(d => d.User)
                    .WithOne(u => u.Doctor)
                    .HasForeignKey<Doctor>(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade); 

            builder.HasOne(d => d.Clinic)
                .WithMany(c => c.Doctors)
                .HasForeignKey(d => d.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(d => d.WalletTransactions)
                .WithOne(t => t.Doctor)
                .HasForeignKey(t => t.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);
        }
    }
}
