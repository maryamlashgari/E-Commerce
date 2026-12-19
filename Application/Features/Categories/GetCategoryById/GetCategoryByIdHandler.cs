using Application.Interfaces.Queries;
using System;
using System.Collections.Generic;
using System.Text;
using Application.Exceptions;

namespace Application.Features.Categories.GetCategoryById
{
    public class GetCategoryByIdHandler
    {
        private readonly ICategoryQueries _categoryQueries;

        public GetCategoryByIdHandler(ICategoryQueries categoryQueries)
        {
            _categoryQueries = categoryQueries;
        }

        public async Task<GetCategoryByIdResponse> Handle(GetCategoryByIdRequest request)
        {
            var category = await _categoryQueries.GetByIdAsync(request.Id);
            if (category is null)
            {
                throw new NotFoundException($"The Category With Id: {request.Id} Not Found!!");
            }

            return new GetCategoryByIdResponse
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }
    }
}
