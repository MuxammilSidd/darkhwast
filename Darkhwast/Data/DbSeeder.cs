using Darkhwast.Models;
using Darkhwast.Services;

namespace Darkhwast.Data
{
    /// <summary>
    /// Seeds initial data into the database: roles, categories, default admin, and sample users.
    /// </summary>
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Seed Roles
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { RoleName = "Admin" },
                    new Role { RoleName = "User" }
                );
                context.SaveChanges();
            }

            // Seed Categories
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { CategoryName = "Technical" },
                    new Category { CategoryName = "Maintenance" },
                    new Category { CategoryName = "HR" },
                    new Category { CategoryName = "Academic" },
                    new Category { CategoryName = "Other" }
                );
                context.SaveChanges();
            }

            // Seed Users
            if (!context.Users.Any())
            {
                var adminRole = context.Roles.First(r => r.RoleName == "Admin");
                var userRole = context.Roles.First(r => r.RoleName == "User");

                context.Users.AddRange(
                    new User
                    {
                        FullName = "System Admin",
                        Email = "admin@darkhwast.com",
                        PasswordHash = PasswordHasher.Hash("admin123"),
                        RoleId = adminRole.RoleId,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        FullName = "Ahmed Khan",
                        Email = "ahmed@darkhwast.com",
                        PasswordHash = PasswordHasher.Hash("user123"),
                        RoleId = userRole.RoleId,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        FullName = "Sara Ali",
                        Email = "sara@darkhwast.com",
                        PasswordHash = PasswordHasher.Hash("user123"),
                        RoleId = userRole.RoleId,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                );
                context.SaveChanges();
            }

            // Seed sample complaints
            if (!context.Complaints.Any())
            {
                var ahmed = context.Users.First(u => u.Email == "ahmed@darkhwast.com");
                var sara = context.Users.First(u => u.Email == "sara@darkhwast.com");
                var technicalCat = context.Categories.First(c => c.CategoryName == "Technical");
                var maintenanceCat = context.Categories.First(c => c.CategoryName == "Maintenance");
                var academicCat = context.Categories.First(c => c.CategoryName == "Academic");

                context.Complaints.AddRange(
                    new Complaint
                    {
                        Title = "Wi-Fi not working in Lab 3",
                        Description = "The Wi-Fi connection in Computer Lab 3 has been down since Monday. Students are unable to access online resources during class.",
                        CategoryId = technicalCat.CategoryId,
                        Priority = "High",
                        Status = "Pending",
                        SubmittedByUserId = ahmed.UserId,
                        CreatedAt = DateTime.Now.AddDays(-3)
                    },
                    new Complaint
                    {
                        Title = "Broken chair in Room 201",
                        Description = "There is a broken chair in Room 201 that poses a safety hazard. It needs to be replaced or repaired.",
                        CategoryId = maintenanceCat.CategoryId,
                        Priority = "Medium",
                        Status = "Pending",
                        SubmittedByUserId = ahmed.UserId,
                        CreatedAt = DateTime.Now.AddDays(-2)
                    },
                    new Complaint
                    {
                        Title = "Course registration issue",
                        Description = "Unable to register for CS-301. The system shows the course as full but the professor confirmed there are seats available.",
                        CategoryId = academicCat.CategoryId,
                        Priority = "High",
                        Status = "Pending",
                        SubmittedByUserId = sara.UserId,
                        CreatedAt = DateTime.Now.AddDays(-1)
                    },
                    new Complaint
                    {
                        Title = "Projector malfunction in Hall A",
                        Description = "The projector in Lecture Hall A is flickering and sometimes turns off mid-presentation. This is disrupting lectures.",
                        CategoryId = technicalCat.CategoryId,
                        Priority = "Critical",
                        Status = "Pending",
                        SubmittedByUserId = sara.UserId,
                        CreatedAt = DateTime.Now
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
