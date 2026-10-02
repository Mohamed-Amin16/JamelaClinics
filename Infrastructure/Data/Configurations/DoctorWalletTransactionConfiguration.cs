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
    public class DoctorWalletTransactionConfiguration : IEntityTypeConfiguration<DoctorWalletTransaction>
    {
        public void Configure(EntityTypeBuilder<DoctorWalletTransaction> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Amount)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            builder.Property(t => t.Type)
                  .IsRequired();

            builder.Property(t => t.Description)
                  .HasMaxLength(500);

            builder.Property(t => t.CreatedAt)
                  .IsRequired();
          
            builder.HasOne(t => t.Doctor)
                  .WithMany(d => d.WalletTransactions)
                  .HasForeignKey(t => t.DoctorId)
                  .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Appointment)
                   .WithOne(a => a.DoctorWalletTransaction)
                   .HasForeignKey<DoctorWalletTransaction>(t => t.AppointmentId)
                   .OnDelete(DeleteBehavior.Restrict);
           
            builder.HasOne(t => t.Employee)
                   .WithMany(e => e.WalletTransactions)
                   .HasForeignKey(t => t.EmployeeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.TreasuryTransaction)
                   .WithOne(tr => tr.DoctorWalletTransaction)
                   .HasForeignKey<DoctorWalletTransaction>(t => t.TreasuryTransactionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
