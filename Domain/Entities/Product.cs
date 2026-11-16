using Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Domain.Entities
{
    public class Product : AuditableEntity
    {
        #region properties
        public int CategoryId { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }

        //public List<OrderItem> OrderItems { get; private set; }
        //public Category Category { get; private set; }
        //Does this entity need this navigation property to perform its business responsibilities?
        //If the answer is no, I remove it.
        #endregion

        protected Product()
        { }

        private static void Validate(string name, decimal price, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("The name must not be Empty!");

            if (name.Length > 200)
                throw new InvalidOperationException("The Length of name must not be more than 200 charactors");
            if (price < 0)
                throw new InvalidOperationException("The price is not valid!");
            if (stockQuantity < 0)
                throw new InvalidOperationException("The Quantity is not valid!");
        }
        public Product(int categoryId, string name, string description, decimal price, int stockQuantity)
        {
            Validate(name, price, stockQuantity);
            CategoryId = categoryId;
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stockQuantity;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(int categoryId, string name, string description, decimal price, int stockQuantity)
        {
            if (categoryId == CategoryId &&
                name == Name &&
                description == Description &&
                price == Price)
            {
                return;
            }
            Validate(name, price, stockQuantity);
            CategoryId = categoryId;
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stockQuantity;
            ModifiedAt = DateTime.UtcNow;
        }

        public void Delete()
        {
            if (IsDeleted)
                return;
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }

        public void Restore()
        {
            if (!IsDeleted)
                return;
            IsDeleted = false;
            DeletedAt = null;
        }
    }
}
