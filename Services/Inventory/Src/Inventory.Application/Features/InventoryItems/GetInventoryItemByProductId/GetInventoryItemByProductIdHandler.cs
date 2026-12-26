using Inventory.Application.Interfaces.Queries;
using System;
using System.Collections.Generic;
using System.Text;
using Inventory.Application.Exceptions;

namespace Inventory.Application.Features.InventoryItems.GetInventoryItemByProductId
{
    public class GetInventoryItemByProductIdHandler
    {
        private readonly IInventoryItemQueries _inventoryItemQueries;

        public GetInventoryItemByProductIdHandler(IInventoryItemQueries inventoryItemQueries)
        {
            _inventoryItemQueries = inventoryItemQueries;
        }

        public async Task<GetInventoryItemByProductIdResponse> Handle(GetInventoryItemByProductIdRequest request)
        {
            var inventoryItem = await _inventoryItemQueries.GetByProductIdAsync(request.ProductId);
            if (inventoryItem is null)
                throw new NotFoundException($"Inventory Item with ProductId:{request.ProductId} Not Found!!");

            return new GetInventoryItemByProductIdResponse()
            {
                ProductId = inventoryItem.ProductId,
                Quantity = inventoryItem.Quantity
            };
        }
    }
}
