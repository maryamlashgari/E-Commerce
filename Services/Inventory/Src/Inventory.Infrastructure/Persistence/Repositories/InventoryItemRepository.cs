using Inventory.Application.Interfaces.UnitOfWork.Repositories;
using Inventory.Domain.Entities;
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
        public InventoryItem Create(InventoryItem item)
        {
            _dbContext.Add(item);
            _dbContext.SaveChanges();
            return item;
        }

        public void Delete(InventoryItem item)
        {
            throw new NotImplementedException();
        }

        public InventoryItem Update(InventoryItem item)
        {
            throw new NotImplementedException();
        }
    }
}
