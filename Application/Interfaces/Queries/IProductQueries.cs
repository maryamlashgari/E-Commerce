using Application.Features.Products.GetAllProducts;
using Application.ReadModels.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Queries
{
    public interface IProductQueries
    {
        Task<List<GetAllProductsReadModel>> GetAllAsync();
    }
}
