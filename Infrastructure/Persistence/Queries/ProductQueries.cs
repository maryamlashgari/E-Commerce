using Application.Features.Products.GetAllProducts;
using Application.Interfaces.Queries;
using Application.ReadModels.Products;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Persistence.Queries
{
    public class ProductQueries : IProductQueries
    {
        private readonly ApplicationDbContext _context;

        public ProductQueries(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<GetAllProductsReadModel>> GetAllAsync()
        {
            return await (
                from p in _context.Products.AsNoTracking()
                join c in _context.Categories.AsNoTracking()
                     on p.CategoryId equals c.Id
                select new GetAllProductsReadModel
                {
                    CategoryId = p.CategoryId,
                    CategoryName = c.Name,
                    Name = p.Name,
                    Price = p.Price,
                    Description = p.Description,
                    StockQuantity = p.StockQuantity
                }).ToListAsync();
        }
    }
}
