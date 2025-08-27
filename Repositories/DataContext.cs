using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Query.Internal;
using OnDemandTest.Models;

namespace OnDemandTest.Repositories
{
    public class DataContext : DbContext
    {
        public virtual DbSet<Employee> Employee { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DataContext() { }
        public DataContext(DbContextOptions<DataContext> options) : base(options) { Database.SetCommandTimeout(3000); }

    }
}
