using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Categories.DeleteCategory
{
    public class DeleteCategoryHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryHandler(IUnitOfWork unitOfWork, ICategoryRepository categoryRepository)
        {
            _unitOfWork = unitOfWork;
            _categoryRepository = categoryRepository;
        }

        public async Task<DeleteCategoryResponse> Handle(DeleteCategoryRequest request)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);
            if (category is null)
            {
                throw new NotFoundException($"The Category With Id: {request.Id} Not Found!!");
            }

            category.Delete();
            await _unitOfWork.SaveChangesAsync();
            return new DeleteCategoryResponse { DeleteDone = true };
        }
    }
}
