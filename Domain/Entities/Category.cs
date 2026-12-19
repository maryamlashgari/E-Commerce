using Domain.Entities.BaseEntities;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Category : AuditableEntity
    {
        #region properties
        public string Name { get; private set; }
        public string Description { get; private set; }
        #endregion
        protected Category() { }
        public Category(string name, string description)
        {
            Validate(name, description);
            Name = name.Trim();
            Description = description.Trim();
            CreatedAt = DateTime.UtcNow;
        }

        private static void Validate(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Category name is required");
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainValidationException("Category description is required");
        }

        public void Update(string name, string description)
        {
            Validate(name, description);
            Name = name.Trim();
            Description = description.Trim();
            ModifiedAt = DateTime.UtcNow;
        }

        public void Delete()
        {
            if(IsDeleted ) return;
            IsDeleted= true;
            DeletedAt = DateTime.UtcNow;
        }
    }
}
