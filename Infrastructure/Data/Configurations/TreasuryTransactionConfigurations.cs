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
    public class TreasuryTransactionConfigurations : IEntityTypeConfiguration<TreasuryTransaction>
    {
        public void Configure(EntityTypeBuilder<TreasuryTransaction> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            
            builder.Property(t => t.Description)
                .HasMaxLength(500);

            builder.HasOne(t => t.User)
                .WithMany(u => u.TreasuryTransactions)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(t => t.Appointment)
                  .WithOne(a => a.TreasuryTransaction)
                  .HasForeignKey<TreasuryTransaction>(t => t.AppointmentId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
