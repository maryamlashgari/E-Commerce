using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.ReadModels.InventoryItems
{
    public class GetInventoryItemByProductIdReadModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
