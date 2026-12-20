using Domain.Entities.BaseEntities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ShoppingCart : AuditableEntity
    {
        #region properties
        public int? CustomerId { get; private set; }
        //public decimal TotalAmount { get; private set; }
        // TotalAmount is not stored in the ShoppingCart.
        // The total depends on the current product prices,
        // which belong to the Product aggregate.
        // The Application layer calculates the current total.
        //public Customer Customer { get; private set; }

        //Hide List
        private readonly List<ShoppingCartItem> _shoppingCartItems = new();
        public IReadOnlyCollection<ShoppingCartItem> ShoppingCartItems => _shoppingCartItems;
        #endregion
        protected ShoppingCart()
        {
        }

        public ShoppingCart(int? customerId)
        {
            CustomerId = customerId;
            CreatedAt = DateTime.UtcNow;
        }

        public void AddItem(int productId)
        {
            var item = _shoppingCartItems.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
                item.ChangeQuantity(item.Quantity + 1);
            else
            {
                item = new(productId, 1);
                _shoppingCartItems.Add(item);
            }
        }

        public void RemoveItem(int productId)
        {
            var item = _shoppingCartItems.FirstOrDefault(i => i.ProductId == productId) ?? throw new InvalidOperationException("Item not found");
            if (item.Quantity == 1)
                _shoppingCartItems.Remove(item);
            else
                item.ChangeQuantity(item.Quantity - 1);
        }

        public void AssignToCustomer(int customerId)
        {
            if (customerId <= 0)
                throw new InvalidOperationException("Customer is required.");

            CustomerId = customerId;
            ModifiedAt = DateTime.UtcNow;
        }

    }
}
