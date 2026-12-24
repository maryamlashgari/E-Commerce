using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces.UnitOfWork.Repositories
{
    public interface IInventoryItemRepository
    {

        Task<InventoryItem> AddAsync(InventoryItem item);
        Task<InventoryItem?> GetById(int id);
    }
}
