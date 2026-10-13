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
    public class AppointmentConfigurations : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {

            builder.HasKey(a => a.Id);

            builder.Property(a => a.PatientName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.PatientPhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.ConsultationFee)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.DoctorPercentage)
                .HasColumnType("decimal(5,2)");

            builder.Property(a => a.CenterPercentage)
                .HasColumnType("decimal(5,2)");

            builder.Property(a => a.AppointmentDate)
                .IsRequired();

            builder.Property(a => a.DoctorEarnings)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.CenterEarnings)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.DiscountAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.NetAppointmentAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.TotalMaterialsCost)
                .HasColumnType("decimal(18,2)");
            
            builder.Property(a => a.MaterialsDescription)
                .HasMaxLength(500);
            
            
            builder.HasOne(a => a.DoctorSchedule)
                 .WithMany(ds => ds.Appointments)
                 .HasForeignKey(a => a.DoctorScheduleId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Doctor)
                     .WithMany(d => d.Appointments)
                    .HasForeignKey(a => a.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(a => a.Employee)
                   .WithMany(e => e.CreatedAppointments)
                   .HasForeignKey(a => a.EmployeeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.CancelledByEmployee)
                       .WithMany(e => e.CancelledAppointments)
                       .HasForeignKey(a => a.CancelledByEmployeeId)
                       .OnDelete(DeleteBehavior.Restrict);
          
            builder.HasOne(a => a.TreasuryTransaction)
                 .WithOne(t => t.Appointment)
                 .HasForeignKey<TreasuryTransaction>(t => t.AppointmentId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.DoctorWalletTransaction)
                   .WithOne(t => t.Appointment)
                   .HasForeignKey<DoctorWalletTransaction>(t => t.AppointmentId)
                   .OnDelete(DeleteBehavior.Restrict);
            

            builder.HasOne(a => a.DoctorClinic)
                .WithMany(dc => dc.Appointments)
                .HasForeignKey(a => a.DoctorClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(t => t.PaymentMethod)
                .IsRequired(false); 
        }
    }
}

