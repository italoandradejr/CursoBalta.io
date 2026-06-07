using BlogEntityFrame.Data.Mapping;
using BlogEntityFrame.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogEntityFrame.Data
{
    public class BlogDataContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer("Server=Note-Italo\\MSSQLSERVER3;Database=italodb2;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=no");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CategoryMap());
            modelBuilder.ApplyConfiguration(new UserMap());
            modelBuilder.ApplyConfiguration(new PostMap());
        }
    }
}
