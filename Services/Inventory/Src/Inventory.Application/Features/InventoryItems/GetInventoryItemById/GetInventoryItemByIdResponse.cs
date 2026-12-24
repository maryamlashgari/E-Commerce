using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.GetInventoryItemById
{
    public class GetInventoryItemByIdResponse
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
