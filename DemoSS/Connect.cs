using Microsoft.EntityFrameworkCore;
using DemoSS.Models;

namespace DemoSS
{
    public class Connect : DbContext
    {
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Partners> Partners { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Request> Requests { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=../../../DemoDem.db");
        }
    }
}