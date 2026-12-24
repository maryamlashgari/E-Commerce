using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        public  Task<int> SaveChangesAsync();
    }
}
