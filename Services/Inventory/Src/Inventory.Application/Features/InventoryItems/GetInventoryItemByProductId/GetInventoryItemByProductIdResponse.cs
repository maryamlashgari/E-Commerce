using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.GetInventoryItemByProductId
{
    public class GetInventoryItemByProductIdResponse
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 0;
    }
}
