using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ReadModels.Products
{
    public class GetAllProductsReadModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
