using Microsoft.EntityFrameworkCore;

namespace WebApplication12.Model.Data
{
    public class NewApiDb : DbContext
    {
        public NewApiDb(DbContextOptions options) : base(options)
        {


        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfigurationsFromAssembly(typeof(NewApiDb).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Brand> brands { get; set; }
        public DbSet<Model> models { get; set; }

    }
}
