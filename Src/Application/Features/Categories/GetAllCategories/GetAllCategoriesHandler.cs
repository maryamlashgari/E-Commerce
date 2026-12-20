using Application.Interfaces.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.GetAllCategories
{
    public class GetAllCategoriesHandler
    {
        private readonly ICategoryQueries _categoryQueries;

        public GetAllCategoriesHandler(ICategoryQueries categoryQueries)
        {
            _categoryQueries = categoryQueries;
        }

        public async Task<List<GetAllCategoriesResponse>> Handle()
        {
            var categories = await _categoryQueries.GetAllAsync();
            return categories.Select(c => new GetAllCategoriesResponse
            {
                Name = c.Name,
                Description = c.Description
            }).ToList();
        }
    }
}
