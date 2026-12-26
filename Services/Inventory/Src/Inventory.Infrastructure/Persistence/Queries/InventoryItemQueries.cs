using Inventory.Application.Interfaces.Queries;
using Inventory.Application.ReadModels.InventoryItems;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence.Queries
{
    public class InventoryItemQueries : IInventoryItemQueries
    {
        private readonly ApplicationDbContext _dbContext;

        public InventoryItemQueries(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<GetAllInventoryItemReadModel>> GetAllAsync()
        {
            return await _dbContext.InventoryItems.AsNoTracking()
                .Select(i => new GetAllInventoryItemReadModel
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToListAsync();
        }

        public async Task<GetInventoryItemByIdReadModel> GetByIdAsync(int id)
        {
            var inventoryItem = await _dbContext.InventoryItems.AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);
            return new GetInventoryItemByIdReadModel()
            {
                Id = inventoryItem.Id,
                ProductId = inventoryItem.ProductId,
                Quantity = inventoryItem.Quantity
            };
        }

        public async Task<GetInventoryItemByProductIdReadModel> GetByProductIdAsync(int productId)
        {
            var inventoryItem = await _dbContext.InventoryItems.AsNoTracking().FirstOrDefaultAsync(i => i.ProductId == productId);
            return new GetInventoryItemByProductIdReadModel()
            {
                Id = inventoryItem.Id,
                ProductId = inventoryItem.ProductId,
                Quantity = inventoryItem.Quantity
            };
        }
    }
}
