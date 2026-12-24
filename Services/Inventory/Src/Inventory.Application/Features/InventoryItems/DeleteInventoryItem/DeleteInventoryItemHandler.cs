using Inventory.Application.Interfaces.Repositories;
using Inventory.Application.Interfaces.UnitOfWork;
using Inventory.Application.Exceptions;

namespace Inventory.Application.Features.InventoryItems.DeleteInventoryItem
{
    public class DeleteInventoryItemHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryItemRepository _inventoryItemRepository;

        public DeleteInventoryItemHandler(IUnitOfWork unitOfWork, IInventoryItemRepository inventoryItemRepository)
        {
            _unitOfWork = unitOfWork;
            _inventoryItemRepository = inventoryItemRepository;
        }

        public async Task<DeleteInventoryItemResponse> Handle(DeleteInventoryItemRequest request)
        {
            var inventoryItem = await _inventoryItemRepository.GetByIdAsync(request.Id);
            if (inventoryItem is null)
                throw new NotFoundException($"The Inventory Item with Id:{request.Id} Not Found!!");

            inventoryItem.Delete();
            await _unitOfWork.SaveChangesAsync();
            return new DeleteInventoryItemResponse { DeleteDone = true };
        }
    }
}
