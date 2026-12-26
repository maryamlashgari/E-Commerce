using Inventory.Application.Interfaces.UnitOfWork;
using Inventory.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Inventory.Application.Exceptions;

namespace Inventory.Application.Features.InventoryItems.UpdateInventoryItem
{
    public class UpdateInventoryItemHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryItemRepository _inventoryItemRepository;
        public UpdateInventoryItemHandler(IUnitOfWork unitOfWork, IInventoryItemRepository inventoryItemRepository)
        {
            _unitOfWork = unitOfWork;
            _inventoryItemRepository = inventoryItemRepository;
        }

        public async Task<UpdateInventoryItemResponse> Handle(UpdateInventoryItemRequest request)
        {
            var inventoryItem = await _inventoryItemRepository.GetByIdAsync(request.Id);
            if (inventoryItem == null)
            {
                throw new NotFoundException($"Inventory Item with Id: {request.Id} Not Found!!");
            }
            inventoryItem.Update(request.ProductId, request.Quantity);
            await _unitOfWork.SaveChangesAsync();
            return new UpdateInventoryItemResponse
            {
                Id = request.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };
        }
    }
}
