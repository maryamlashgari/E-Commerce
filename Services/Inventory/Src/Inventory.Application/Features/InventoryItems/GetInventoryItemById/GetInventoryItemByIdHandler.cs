using Inventory.Application.Interfaces.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.GetInventoryItemById
{
    public class GetInventoryItemByIdHandler
    {
        private readonly IInventoryItemQueries _inventoryItemQueries;

        public GetInventoryItemByIdHandler(IInventoryItemQueries inventoryItemQueries)
        {
            _inventoryItemQueries = inventoryItemQueries;
        }

        public async Task<GetInventoryItemByIdResponse> Handle(GetInventoryItemByIdRequest request)
        {
            var inventoryItem = await _inventoryItemQueries.GetByIdAsync(request.Id);
            return new GetInventoryItemByIdResponse()
            {
                ProductId = inventoryItem.ProductId,
                Quantity = inventoryItem.Quantity
            };
        }
    }
}
