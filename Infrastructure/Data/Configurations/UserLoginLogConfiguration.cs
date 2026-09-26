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
    public class UserLoginLogConfiguration : IEntityTypeConfiguration<UserLoginLog>
    {
        public void Configure(EntityTypeBuilder<UserLoginLog> builder)
        {
            builder.ToTable("UserLoginLogs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .IsRequired(false);

            builder.Property(x => x.Username)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Roles)
                .HasMaxLength(250);

            builder.Property(x => x.DeviceInfo)
                .HasMaxLength(500);

            builder.Property(x => x.FailureReason)
                .HasMaxLength(200);

            builder.HasOne(x => x.User)
                .WithMany(u => u.LoginLogs)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
