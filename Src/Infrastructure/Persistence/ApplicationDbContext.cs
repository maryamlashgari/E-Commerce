using Domain.Entities;
using Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Person> Persons => Set<Person>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder is an object that EF Core gives us. and it's job is
            //"Tell me how your entities should be mapped to the database."
            base.OnModelCreating(modelBuilder);

            //"Dear EF Core, search the same assembly that contains ApplicationDbContext and automatically apply every entity configuration you find."
            //Instead of writing 3 lines below
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            //modelBuilder.ApplyConfiguration(new ProductConfiguration());
            //modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            //modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            //EF Core automatically scans the assembly and finds every class implementing
            //This means every time you create a new configuration class, you don't have to remember to register it.
        }
    }
}
