using ERP.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.WebAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 初始化一个管理员用户
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                // PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), // 用BCrypt加密
                PasswordHash = "$2a$11$3Qp6Xh9cFzNwP2L7sR4tK.uM5vW1xY2zA3B4C5D6E7F8G9H0I1J2K",
                Role = "Admin",
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)

            });
        }
    }
}
