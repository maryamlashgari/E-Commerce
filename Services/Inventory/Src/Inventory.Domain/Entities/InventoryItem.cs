using Inventory.Domain.Entities.BaseEntities;
using Inventory.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Entities
{
    public class InventoryItem:AuditableEntity
    {
        public int ProductId { get; private set; }

        public int Quantity { get; private set; }

        private InventoryItem()
        {
        }

        public InventoryItem(int productId, int quantity)
        {
            if (productId <= 0)
                throw new DomainValidationException("Invalid ProductId");

            if (quantity < 0)
                throw new DomainValidationException("Quantity cannot be negative");

            ProductId = productId;
            Quantity = quantity;
        }

        public void Increase(int quantity)
        {
            if (quantity <= 0)
                throw new DomainValidationException("Quantity must be greater than zero");

            Quantity += quantity;
        }

        public void Decrease(int quantity)
        {
            if (quantity <= 0)
                throw new DomainValidationException("Quantity must be greater than zero");

            if (quantity > Quantity)
                throw new DomainValidationException("Insufficient inventory");

            Quantity -= quantity;
        }

        public void Update(int productId, int quantity)
        {
            if (productId <= 0)
                throw new DomainValidationException("Invalid ProductId");

            if (quantity < 0)
                throw new DomainValidationException("Quantity cannot be negative");

            ProductId = productId;
            Quantity = quantity;
        }

        public void Delete()
        {
            if (IsDeleted)
                return;
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }
    }
}
