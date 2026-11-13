using Application.Features.Categories.CreateCategory;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly CreateCategoryHandler _createCategoryHandler;

        public CategoriesController(CreateCategoryHandler createCategoryHandler)
        {
            _createCategoryHandler = createCategoryHandler;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var categoryId = await _createCategoryHandler.Handle(request);
            return Ok(categoryId);
        }
    }
}
