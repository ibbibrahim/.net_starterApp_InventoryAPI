using Xunit;
using Moq;
using FluentAssertions;
using InventoryAPI.Controllers;
using InventoryAPI.Services;
using InventoryAPI.Dtos;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _serviceMock;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _serviceMock = new Mock<IProductService>();
            _controller = new ProductsController(_serviceMock.Object);
        }

        [Fact]
        public async Task Post_ValidProduct_ReturnsCreatedAtAction()
        {
            // Arrange
            var dto = new CreateProductDto
            {
                Name = "Test Product",
                SKU = "SKU123",
                Price = 10.99m,
                Quantity = 100
            };

            var createdProduct = new ProductDto
            {
                Id = 1,
                Name = dto.Name,
                SKU = dto.SKU,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CreatedAt = System.DateTime.UtcNow
            };

            _serviceMock
                .Setup(s => s.CreateAsync(dto))
                .ReturnsAsync(createdProduct);

            // Act
            var result = await _controller.Post(dto);

            // Assert
            var createdAt = result as CreatedAtActionResult;
            createdAt.Should().NotBeNull();
            createdAt!.StatusCode.Should().Be(201);
            var product = createdAt.Value as ProductDto;
            product!.Name.Should().Be("Test Product");
        }

        [Fact]
        public async Task Post_InvalidProduct_ReturnsBadRequest()
        {
            // Arrange
            var dto = new CreateProductDto
            {
                Name = "", // invalid
                SKU = "SKU123",
                Price = 10.99m,
                Quantity = 100
            };

            _controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await _controller.Post(dto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }
    }
}
