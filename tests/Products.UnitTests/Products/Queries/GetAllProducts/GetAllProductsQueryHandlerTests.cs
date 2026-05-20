namespace Products.UnitTests.Products.Queries.GetAllProducts;

using FluentAssertions;
using Moq;
using global::Products.Application.Features.Products.Queries.GetAllProducts;
using global::Products.Application.Repositories;
using global::Products.Domain.Entities;
using Xunit;

public sealed class GetAllProductsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsAllProducts()
    {
        var products = new List<Product>
        {
            Product.Create("Product 1", "Desc 1", 10m, "Red", 5),
            Product.Create("Product 2", "Desc 2", 20m, "Blue", 10)
        };

        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var handler = new GetAllProductsQueryHandler(productRepository.Object);

        var result = await handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Product 1");
        result[1].Name.Should().Be("Product 2");
    }

    [Fact]
    public async Task Handle_NoProducts_ReturnsEmptyList()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new GetAllProductsQueryHandler(productRepository.Object);

        var result = await handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
