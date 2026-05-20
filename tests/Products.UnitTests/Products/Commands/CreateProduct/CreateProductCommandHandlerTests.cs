namespace Products.UnitTests.Products.Commands.CreateProduct;

using FluentAssertions;
using Moq;
using global::Products.Application.DTOs;
using global::Products.Application.Features.Products.Commands.CreateProduct;
using global::Products.Application.Repositories;
using global::Products.Domain.Entities;
using Xunit;

public sealed class CreateProductCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidCommand_ReturnsProductId()
    {
        var productRepository = new Mock<IProductRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();

        var handler = new CreateProductCommandHandler(productRepository.Object, unitOfWork.Object);
        var command = new CreateProductCommand(new CreateProductDto
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Colour = "Red",
            StockQuantity = 10
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        productRepository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
