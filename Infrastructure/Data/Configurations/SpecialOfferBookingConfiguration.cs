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
    public class SpecialOfferBookingConfiguration : IEntityTypeConfiguration<SpecialOfferBooking>
    {
        public void Configure(EntityTypeBuilder<SpecialOfferBooking> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.PatientName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.PatientPhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(b => b.PatientAddress)
                .HasMaxLength(250);

            builder.Property(b => b.PaidAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(b => b.PaymentMethod)
                .IsRequired();

            builder.HasOne(b => b.Employee)
                .WithMany(e => e.SpecialOfferBookings)
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Appointment)
                .WithOne(a => a.SpecialOfferBooking)
                .HasForeignKey<SpecialOfferBooking>(b => b.AppointmentId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
