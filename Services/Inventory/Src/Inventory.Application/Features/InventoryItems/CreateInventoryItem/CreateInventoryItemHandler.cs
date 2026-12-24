using Inventory.Application.Interfaces.UnitOfWork;
using Inventory.Application.Interfaces.UnitOfWork.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Inventory.Domain.Entities;

namespace Inventory.Application.Features.InventoryItems.CreateInventoryItem
{
    internal class CreateInventoryItemHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryItemRepository _inventoryItemRepository;

        public CreateInventoryItemHandler(IUnitOfWork unitOfWork, IInventoryItemRepository inventoryItemRepository)
        {
            _unitOfWork = unitOfWork;
            _inventoryItemRepository = inventoryItemRepository;
        }
        public async Task<CreateInventoryItemResponse> Handle(CreateInventoryItemRequest request)
        {
            var inventoryItem = new InventoryItem(request.ProductId, request.Quantity);
            await _inventoryItemRepository.AddAsync(inventoryItem);
            await _unitOfWork.SaveChangesAsync();
            return new CreateInventoryItemResponse()
            {
                Id = inventoryItem.Id,
                ProductId = inventoryItem.ProductId,
                Quantity = inventoryItem.Quantity
            };
        }
    }
}
