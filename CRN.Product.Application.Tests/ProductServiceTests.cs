using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CRN.Product.Application.Services;
using CRN.Product.Application.Interfaces;
using ProductEntity = CRN.Product.Domain.Entities.Product;


namespace CRN.Product.Application.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAllProductsAsync_ShouldReturnProducts()
        {
            // Arrange
            var mockRepo = new Mock<IProductRepository>();

            var products = new List<ProductEntity>
            {
                new ProductEntity
                {
                    Id = 1,
                    ProductName = "Laptop",
                    CreatedBy = "Admin",
                    CreatedOn = DateTime.UtcNow
                },
                new ProductEntity
                {
                    Id = 2,
                    ProductName = "Mouse",
                    CreatedBy = "Admin",
                    CreatedOn = DateTime.UtcNow
                }
            };

            mockRepo.Setup(r => r.GetAllAsync())
                    .ReturnsAsync(products);

            var service = new ProductService(mockRepo.Object);

            // Act
            var result = await service.GetAllProductsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }
    }
}
