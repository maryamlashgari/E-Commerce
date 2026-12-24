using Inventory.Application.Interfaces.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.GetAllInventoryItems
{
    public class GetAllInventoryItemsHandler
    {
        private readonly IInventoryItemQueries _inventoryItemQueries;

        public GetAllInventoryItemsHandler(IInventoryItemQueries inventoryItemQueries)
        {
            _inventoryItemQueries = inventoryItemQueries;
        }

        public async Task<List<GetAllInventoryItemsResponse>> Handle()
        {
            var inventoryItems = await _inventoryItemQueries.GetAllAsync();
            return inventoryItems.Select(i => new GetAllInventoryItemsResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity
            }).ToList();
        }
    }
}
