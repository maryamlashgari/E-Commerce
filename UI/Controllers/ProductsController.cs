using Application.Features.Products.CreateProcuct;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly CreateProductHandler _createProductHandler;

        public ProductsController(CreateProductHandler createProductHandler)
        {
            this._createProductHandler = createProductHandler;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var response = await _createProductHandler.Handle(request);
            return Ok(response);
        }
    }
}
