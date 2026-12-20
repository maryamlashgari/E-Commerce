using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.UpdateCategory
{
    public class UpdateCategoryHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryRepository _categoryRepository;

        public UpdateCategoryHandler(IUnitOfWork unitOfWork, ICategoryRepository categoryRepository)
        {
            _unitOfWork = unitOfWork;
            _categoryRepository = categoryRepository;
        }

        public async Task<UpdateCategoryResponse> Handle(UpdateCategoryRequest request)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);
            if (category is null)
            {
                throw new NotFoundException($"The Category with Id: {request.Id} Not Found!!");
            }
            category.Update(request.Name, request.Description);
            await _unitOfWork.SaveChangesAsync();
            return new UpdateCategoryResponse { Name = category.Name, Description = category.Description };

        }
    }
}
