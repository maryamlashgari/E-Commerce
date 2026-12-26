using Inventory.Application.Interfaces.Repositories;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Infrastructure.Persistence.Repositories
{
    public class InventoryItemRepository : IInventoryItemRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public InventoryItemRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<InventoryItem> AddAsync(InventoryItem item)
        {
            await _dbContext.AddAsync(item);
            return item;
        }

        public async Task<InventoryItem?> GetByIdAsync(int id)
        {
            return await _dbContext.InventoryItems.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<InventoryItem?> GetByProductIdAsync(int productId)
        {
            return await _dbContext.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
        }
    }
}
