using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.UpdateCategory
{
    public class UpdateCategoryRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
