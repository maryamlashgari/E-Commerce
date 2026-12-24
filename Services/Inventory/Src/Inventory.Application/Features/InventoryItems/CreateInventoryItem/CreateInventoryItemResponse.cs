using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.CreateInventoryItem
{
    internal class CreateInventoryItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get;  set; }

        public int Quantity { get;  set; }
    }
}
