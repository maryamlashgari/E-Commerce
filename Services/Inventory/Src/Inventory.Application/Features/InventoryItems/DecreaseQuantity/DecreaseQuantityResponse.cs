using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.DecreaseQuantity
{
    public class DecreaseQuantityResponse
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
