using Application.Interfaces.Queries;
using Application.Interfaces.Repositories;
using Application.ReadModels.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Products.GetAllProducts
{
    public class GetAllProductsHandler
    {
        private readonly IProductQueries _productQueries ;

        public GetAllProductsHandler(IProductQueries productQueries)
        {
            _productQueries = productQueries;
        }

        public async Task<List<GetAllProductsResponse>> Handle()
        {
            List<GetAllProductsReadModel> products = await _productQueries.GetAllAsync();
           return products.Select(p=>new GetAllProductsResponse
            {
                CategoryId = p.CategoryId,
                CategoryName= p.CategoryName,
                Description= p.Description,
                Name = p.Name,
                Price= p.Price,
                StockQuantity= p.StockQuantity
            }).ToList();
        }
    }
}
