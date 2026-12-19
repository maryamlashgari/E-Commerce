using Application.Interfaces.Queries;
using Application.ReadModels.Category;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Queries
{
    public class CategoryQueries : ICategoryQueries
    {
        private readonly ApplicationDbContext _context;

        public CategoryQueries(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<GetAllCategoriesReadModel>> GetAllAsync()
        {
            return await _context.Categories.Select(c => new GetAllCategoriesReadModel
            {
                Name = c.Name,
                Description = c.Description
            }).AsNoTracking().ToListAsync();
        }

        public async Task<GetCategoryByIdReadModel?> GetByIdAsync(int id)
        {
            var category = await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
            return new GetCategoryByIdReadModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }
    }
}
