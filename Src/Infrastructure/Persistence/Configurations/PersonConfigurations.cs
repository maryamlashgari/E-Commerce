using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    internal class PersonConfigurations : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("Persons");
            builder.Property(p => p.FirstName).IsRequired().HasMaxLength(200);
            builder.Property(p => p.LastName).IsRequired().HasMaxLength(300);
            builder.Property(p => p.NationalCode).IsRequired().IsUnicode(false).HasMaxLength(10);
            builder.HasIndex(p => p.NationalCode).IsUnique();
            builder.Property(p => p.BirthDate).HasColumnType("date");
            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}
