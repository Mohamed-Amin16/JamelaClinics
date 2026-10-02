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
    public class SpecialOfferConfiguration : IEntityTypeConfiguration<SpecialOffer>
    {
        public void Configure(EntityTypeBuilder<SpecialOffer> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(o => o.Description)
                .HasMaxLength(500);

            builder.Property(o => o.OfferPrice)
                .HasColumnType("decimal(18,2)");

            builder.HasMany(o => o.Bookings)
                .WithOne(b => b.SpecialOffer)
                .HasForeignKey(b => b.SpecialOfferId)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
