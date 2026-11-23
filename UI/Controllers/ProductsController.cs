using Application.Features.Products.CreateProcuct;
using Application.Features.Products.DeleteProduct;
using Application.Features.Products.GetAllProducts;
using Application.Features.Products.RestoreProduct;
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
        private readonly DeleteProductHandler _deleteProductHandler;
        private readonly GetAllProductsHandler _getAllProductsHandler;
        private readonly RestoreProductHandler _restoreProductHandler;

        public ProductsController(CreateProductHandler createProductHandler,
            UpdateProductHandler updateProductHandler,
            DeleteProductHandler deleteProductHandler,
            GetAllProductsHandler getAllProductsHandler,
            RestoreProductHandler restoreProductHandler
            )
        {
            _createProductHandler = createProductHandler;
            _updateProductHandler = updateProductHandler;
            _deleteProductHandler = deleteProductHandler;
            _getAllProductsHandler = getAllProductsHandler;
            _restoreProductHandler = restoreProductHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var response = await _getAllProductsHandler.Handle();
            return Ok(response);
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

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            var response = await _deleteProductHandler.Handle(new DeleteProductRequest() { ProductId = Id });
            return Ok(response);
        }

        [HttpPatch("{Id}")]
        public async Task<IActionResult> Restore(int Id)
        {
            var response = await _restoreProductHandler.Handle(new RestoreProductRequest { ProductId = Id });
            return Ok(response);
        }
    }

}
