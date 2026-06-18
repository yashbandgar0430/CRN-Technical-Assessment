using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductEntity = CRN.Product.Domain.Entities.Product;

namespace CRN.Product.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductEntity>> GetAllAsync();

        Task<ProductEntity?> GetByIdAsync(int id);

        Task<ProductEntity> AddAsync(ProductEntity product);

        Task<ProductEntity> UpdateAsync(ProductEntity product);

        Task<bool> DeleteAsync(int id);

    }
}
