using Application.Interfaces.Queries;
using Application.Interfaces.Repositories;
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
            return  await _productQueries.GetAllAsync();
        }
    }
}
