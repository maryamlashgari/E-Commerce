using Inventory.Application.Interfaces.Repositories;
using Inventory.Application.Interfaces.UnitOfWork;
using Inventory.Application.Exceptions;

namespace Inventory.Application.Features.InventoryItems.IncreaseQuantity
{
    public class IncreaseQuantityHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryItemRepository _inventoryItemRepository;

        public IncreaseQuantityHandler(IUnitOfWork unitOfWork, IInventoryItemRepository inventoryItemRepository)
        {
            _unitOfWork = unitOfWork;
            _inventoryItemRepository = inventoryItemRepository;
        }

        public async Task<IncreaseQuantityResponse> Handle(IncreaseQuantityRequest request)
        {
            var inventoryItem = await _inventoryItemRepository.GetByProductIdAsync(request.ProductId);
            if (inventoryItem is null)
                throw new NotFoundException($"The InventoryItem with productId:{request.ProductId} Not Found!!");

            inventoryItem.Increase(request.Quantity);
            await _unitOfWork.SaveChangesAsync();
            return new IncreaseQuantityResponse()
            {
                ProductId = inventoryItem.ProductId,
                Quantity = inventoryItem.Quantity
            };
        }
    }
}
