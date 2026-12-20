using Application.Features.Categories.CreateCategory;
using Application.Features.Categories.DeleteCategory;
using Application.Features.Categories.GetAllCategories;
using Application.Features.Categories.GetCategoryById;
using Application.Features.Categories.UpdateCategory;
using Application.ReadModels.Category;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly CreateCategoryHandler _createCategoryHandler;
        private readonly GetCategoryByIdHandler _getCategoryByIdHandler;
        private readonly GetAllCategoriesHandler _getAllCategoriesHandler;
        private readonly UpdateCategoryHandler _updateCategoryHandler;
        private readonly DeleteCategoryHandler _deleteCategoryHandler;

        public CategoriesController(CreateCategoryHandler createCategoryHandler,
            GetCategoryByIdHandler getCategoryByIdHandler,
            GetAllCategoriesHandler getAllCategoriesHandler,
            UpdateCategoryHandler updateCategoryHandler,
            DeleteCategoryHandler deleteCategoryHandler)
        {
            _createCategoryHandler = createCategoryHandler;
            _getCategoryByIdHandler = getCategoryByIdHandler;
            _getAllCategoriesHandler = getAllCategoriesHandler;
            _updateCategoryHandler = updateCategoryHandler;
            _deleteCategoryHandler = deleteCategoryHandler;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var categoryId = await _createCategoryHandler.Handle(request);
            return Ok(categoryId);
        }

        public async Task<IActionResult> GetById(int id)
        {
            var request = new GetCategoryByIdRequest { Id = id };
            var result = await _getCategoryByIdHandler.Handle(request);
            return Ok(result);
        }

        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _getAllCategoriesHandler.Handle();
            return Ok(result);
        }

        public async Task<IActionResult> Update(UpdateCategoryRequest request)
        {
            var result = await _updateCategoryHandler.Handle(request);
            return Ok(result);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var request = new DeleteCategoryRequest { Id = id };
            var result = await _deleteCategoryHandler.Handle(request);
            return Ok(result);
        }
    }
}
