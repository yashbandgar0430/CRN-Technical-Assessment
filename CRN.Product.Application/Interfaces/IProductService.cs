using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CRN.Product.Application.DTOs;
using ProductEntity = CRN.Product.Domain.Entities.Product;

namespace CRN.Product.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductEntity>> GetAllProductsAsync();

        Task<ProductEntity?> GetProductByIdAsync(int id);

        Task<ProductEntity> CreateProductAsync(CreateProductDto dto);

        Task<ProductEntity?> UpdateProductAsync(UpdateProductDto dto);

        Task<bool> DeleteProductAsync(int id);
    }
}
