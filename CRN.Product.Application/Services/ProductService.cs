using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CRN.Product.Application.DTOs;
using CRN.Product.Application.Interfaces;
using ProductEntity = CRN.Product.Domain.Entities.Product;




namespace CRN.Product.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductEntity>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<ProductEntity?> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<ProductEntity> CreateProductAsync(CreateProductDto dto)
        {
            var product = new ProductEntity
            {
                ProductName = dto.ProductName,
                CreatedBy = dto.CreatedBy,
                CreatedOn = DateTime.UtcNow
            };

            return await _productRepository.AddAsync(product);
        }

        public async Task<ProductEntity?> UpdateProductAsync(UpdateProductDto dto)
        {
            var existingProduct = await _productRepository.GetByIdAsync(dto.Id);

            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.ProductName = dto.ProductName;
            existingProduct.ModifiedBy = dto.ModifiedBy;
            existingProduct.ModifiedOn = DateTime.UtcNow;

            return await _productRepository.UpdateAsync(existingProduct);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _productRepository.DeleteAsync(id);
        }
    }
}
