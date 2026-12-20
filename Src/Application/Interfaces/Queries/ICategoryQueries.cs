using Application.ReadModels.Category;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Queries
{
    public interface ICategoryQueries
    {
        Task<List<GetAllCategoriesReadModel>> GetAllAsync();
        Task<GetCategoryByIdReadModel?> GetByIdAsync(int id);
    }
}
