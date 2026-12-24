using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            //Imagine EF Core asks you:
            //"Maryam, how should I save a Product Table in the database?"
            builder.ToTable("Products");
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Price).HasPrecision(18, 2);
            builder.HasOne<Category>()
                   .WithMany()
                   .HasForeignKey(f => f.CategoryId)
                   .IsRequired();
            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}
