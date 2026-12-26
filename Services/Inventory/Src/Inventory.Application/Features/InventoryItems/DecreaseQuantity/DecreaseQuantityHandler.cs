using Inventory.Application.Exceptions;
using Inventory.Application.Interfaces.Repositories;
using Inventory.Application.Interfaces.UnitOfWork;
using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Features.InventoryItems.DecreaseQuantity
{
    public class DecreaseQuantityHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryItemRepository _inventoryItemRepository;

        public DecreaseQuantityHandler(IUnitOfWork unitOfWork, IInventoryItemRepository inventoryItemRepository)
        {
            _unitOfWork = unitOfWork;
            _inventoryItemRepository = inventoryItemRepository;
        }

        public async Task<DecreaseQuantityResponse> Handle(DecreaseQuantityRequest request)
        {
            var inventoryItem = await _inventoryItemRepository.GetByProductIdAsync(request.ProductId);
            if (inventoryItem == null)
                throw new NotFoundException($"The product with Id: {request.ProductId} Not Found!!!");

            inventoryItem.Decrease(request.Quantity);
            await _unitOfWork.SaveChangesAsync();
            return new DecreaseQuantityResponse()
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };
        }
    }
}
