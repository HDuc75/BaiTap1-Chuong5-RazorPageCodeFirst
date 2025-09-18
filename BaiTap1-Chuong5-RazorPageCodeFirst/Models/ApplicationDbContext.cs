using BaiTap1_Chuong5_RazorPageCodeFirst.Models;
using Microsoft.EntityFrameworkCore;


namespace BaiTap1_Chuong5_RazorPageCodeFirst.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category>? Categories { get; set; }
        public DbSet<Product>? Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Có thể thêm cấu hình Fluent API cho các ràng buộc nếu cần
        }
    
    
    }
}
