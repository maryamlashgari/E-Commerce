using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ReadModels.Category
{
    public class GetCategoryByIdReadModel
    {
        public int Id { get; set; }
        public string Name { get;  set; }
        public string Description { get;  set; }
    }
}
