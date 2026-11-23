using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Products.GetAllProducts
{
    public class GetAllProductsResponse
    {
        public List<Product> Products { get; set; }
    }
}
