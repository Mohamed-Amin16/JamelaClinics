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
    public class DoctorScheduleConfigurations : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasKey(ds => ds.Id);

            builder.Property(ds => ds.DayName)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(ds => ds.Date)
                .IsRequired();

            builder.Property(ds => ds.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasOne(ds => ds.Doctor)
                .WithMany(d => d.Schedules)
                .HasForeignKey(ds => ds.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(ds => ds.DoctorClinic)
                .WithMany(dc => dc.Schedules)
                .HasForeignKey(ds => ds.DoctorClinicId)
                .OnDelete(DeleteBehavior.Restrict);
           
            builder.HasMany(ds => ds.Appointments)
                .WithOne(a => a.DoctorSchedule)
                .HasForeignKey(a => a.DoctorScheduleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
