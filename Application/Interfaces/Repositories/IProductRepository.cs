using Application.Features.Products.GetAllProducts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> GetByIdToRestoreAsync(int id);
        Task AddAsync(Product product);
    }
}
