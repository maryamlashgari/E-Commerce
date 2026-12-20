using Application.Features.Products.CreateProcuct;
using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Products.DeleteProduct
{
    public class DeleteProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<DeleteProductResponse> Handle(DeleteProductRequest request)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product is null)
                throw new Exception("Product not found");
            product.Delete();
            await _unitOfWork.SaveChangesAsync();
            return new DeleteProductResponse() { ProductId = request.ProductId };
        }
    }
}
