using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.DecreaseQuantity
{
    public class DecreaseQuantityRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
