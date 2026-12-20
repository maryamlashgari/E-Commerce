using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;

namespace Application.Features.Products.UpdateProduct
{
    public class UpdateProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProductHandler(IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<UpdateProductResponse> Handle(UpdateProductRequest request)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);

            if (product is null)
            {
                throw new NotFoundException("Product not found!");
            }

            var categroy = await _categoryRepository.GetByIdAsync(request.CategoryId);
            if (categroy is null)
            {
                throw new Exception("The categoryId is not valid!");
            }
            product.Update(request.CategoryId, request.Name, request.Description,
                request.Price, request.StockQuantity);
            await _unitOfWork.SaveChangesAsync();
            return new UpdateProductResponse { ProductId = product.Id };
        }
    }
}
