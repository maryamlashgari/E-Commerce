using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces.UnitOfWork.Repositories
{
    public interface IInventoryItemRepository
    {

        InventoryItem Create(InventoryItem item);
        InventoryItem Update(InventoryItem item);
        void Delete(InventoryItem item);
    }
}
