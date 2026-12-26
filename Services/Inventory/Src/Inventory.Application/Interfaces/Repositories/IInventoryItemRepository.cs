using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IInventoryItemRepository
    {

        Task<InventoryItem> AddAsync(InventoryItem item);
        Task<InventoryItem?> GetByIdAsync(int id);
        Task<InventoryItem?> GetByProductIdAsync(int productId);
    }
}
