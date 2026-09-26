using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class ContextSeed
    {
        public static async Task SeedAdminUserAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            string adminRole = "Admin";
            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }

            var adminUsers = await userManager.GetUsersInRoleAsync(adminRole);

            if (!adminUsers.Any())
            {
                var defaultAdminUser = new User
                {
                    UserName = "Admin@JamelaClinic",
                    Email = "admin@JamelaClinic.com",
                    FullName = "System Administrator",
                    EmailConfirmed = true,
                    
                };
                var result = await userManager.CreateAsync(defaultAdminUser, "Admin@123321");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(defaultAdminUser, adminRole);

                    var employeeExists = await context.Employees.AnyAsync(e => e.UserId == defaultAdminUser.Id);
                    if (!employeeExists)
                    {
                        var adminEmployee = new Employee
                        {
                            UserId = defaultAdminUser.Id,
                            User= defaultAdminUser,
                            IsActive = true
                        };
                        await context.Employees.AddAsync(adminEmployee);
                        await context.SaveChangesAsync();
                    }
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Admin Seeding Failed! Identity Errors: {errors}");
                }

            }
        }
    }
}
