using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.BaseEntities
{
    public class AuditableEntity : BaseEntity
    {
        public DateTime CreatedAt { get; protected set; }
        public DateTime? ModifiedAt { get; protected set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
