using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Products.RestoreProduct
{
    public class RestoreProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RestoreProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RestoreProductResponse> Handle(RestoreProductRequest request)
        {
            var product = await _productRepository.GetByIdToRestoreAsync(request.ProductId);
            if (product is null)
                throw new Exception("Product Not Found!!");
            product.Restore();
            await _unitOfWork.SaveChangesAsync();
            return new RestoreProductResponse() { ProductId = request.ProductId };
        }
    }
}
