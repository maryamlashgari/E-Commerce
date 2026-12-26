using Inventory.Application.ReadModels.InventoryItems;
using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces.Queries
{
    public interface IInventoryItemQueries
    {
        Task<GetInventoryItemByIdReadModel> GetByIdAsync(int id);
        Task<GetInventoryItemByProductIdReadModel> GetByProductIdAsync(int productId);
        Task<List<GetAllInventoryItemReadModel>> GetAllAsync();
    }
}
