using Application.Features.Products.CreateProcuct;
using Application.Features.Products.UpdateProduct;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly CreateProductHandler _createProductHandler;
        private readonly UpdateProductHandler _updateProductHandler;

        public ProductsController(CreateProductHandler createProductHandler,
            UpdateProductHandler updateProductHandler)
        {
            _createProductHandler = createProductHandler;
            _updateProductHandler = updateProductHandler;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var response = await _createProductHandler.Handle(request);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductRequest request)
        {
            var responce = await _updateProductHandler.Handle(request);
            return Ok(responce);
        }

    }

}
