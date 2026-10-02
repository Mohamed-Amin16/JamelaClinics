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
    public class OfferOrderConfiguration : IEntityTypeConfiguration<OfferOrder>
    {
        public void Configure(EntityTypeBuilder<OfferOrder> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(o => o.PaidAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(o => o.RemainingAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(o => o.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(o => o.Employee)
                .WithMany(e => e.OfferOrders)
                .HasForeignKey(o => o.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(o => o.TreasuryTransactions)
                 .WithOne(t => t.OfferOrder)
                 .HasForeignKey(t => t.OfferOrderId)
                 .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
