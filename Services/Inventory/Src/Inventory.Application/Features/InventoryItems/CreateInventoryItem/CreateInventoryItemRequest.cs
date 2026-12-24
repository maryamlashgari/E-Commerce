using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.CreateInventoryItem
{
    internal class CreateInventoryItemRequest
    {
        public int ProductId { get; private set; }

        public int Quantity { get; private set; }
    }
}
