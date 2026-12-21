using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Entities.BaseEntities
{
    public class BaseEntity
    {
        public int Id { get; protected set; }
    }
}
