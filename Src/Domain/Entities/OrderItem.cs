using Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class OrderItem : AuditableEntity
    {
        #region properties
        public int OrderId { get; private set; }
        public int ProductId { get; private set; }
        public string ProductName { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        //Does this entity need this navigation property to perform its business responsibilities?
        //If the answer is no, I remove it.
        //public Order Order { get; private set; }
        //public Product Product { get; private set; }
        public decimal SubTotal => Quantity * UnitPrice;
        #endregion

        protected OrderItem()
        {
        }

        private static void Validate(string productName, int quantity, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new InvalidOperationException("The Product Name is required");
            if (quantity < 1)
                throw new InvalidOperationException("The quantity should be more than 1");
            if (unitPrice < 0)
                throw new InvalidOperationException("The UnitPrice is Invalid");

        }

        public OrderItem(int productId, string productName, int quantity, decimal unitPrice)
        {
            Validate(productName, quantity, unitPrice);
            ProductId = productId;
            ProductName = productName.Trim();
            Quantity = quantity;
            UnitPrice = unitPrice;
            CreatedAt = DateTime.Now;
        }

        public void ChangeQuantity(int quantity)
        {
            Quantity = quantity;
        }
    }
}
