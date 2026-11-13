using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.CreateCategory
{
    public class CreateCategoryHandler
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCategoryHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateCategoryResponse> Handle(CreateCategoryRequest request)
        {
            Category category = new(request.Name, request.Description);
            await _categoryRepository.AddAsync(category);
            var categoryId = await _unitOfWork.SaveChangesAsync();
            return new CreateCategoryResponse() { CategoryId = categoryId };
        }
    }
}
