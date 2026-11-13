using Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ShoppingCartItem : AuditableEntity
    {
        #region properties
        public int ProductId { get; private set; }
        public int ShoppingCartId { get; private set; }
        public int Quantity { get; private set; }
        #endregion

        protected ShoppingCartItem()
        { }

        public ShoppingCartItem(int productId, int quantity)
        {
            Validate(quantity);
            ProductId = productId;
            Quantity = quantity;
            CreatedAt = DateTime.Now;
        }

        private static void Validate(int quantity)
        {
            if (quantity < 1)
                throw new InvalidOperationException("The  shopping card Item quantity should be more than 1");
        }
        public void ChangeQuantity(int quantity)
        {
            Validate(quantity);
            Quantity = quantity;
            ModifiedAt= DateTime.Now;
        }
    }
}
