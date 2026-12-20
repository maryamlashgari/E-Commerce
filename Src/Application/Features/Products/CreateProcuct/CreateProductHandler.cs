using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Products.CreateProcuct
{
    public class CreateProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateProductResponse> Handle(CreateProductRequest request)
        {
            Product product = new Product(request.CategoryId, request.Name, request.Description, request.Price, request.StockQuantity);
            await _productRepository.AddAsync(product);
            int productId = await _unitOfWork.SaveChangesAsync();
            return new CreateProductResponse { ProductId = productId };
        }
    }
}
